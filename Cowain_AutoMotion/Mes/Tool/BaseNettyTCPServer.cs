using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using DotNetty.Buffers;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 基础NettyServer
    /// </summary>
    public class BaseNettyTCPServer
    {

        #region 基础属性

        //启动状态,启动后不允许重复启动
        public bool runStatus;

        //服务端的端口
        public int port;

        //发送数据/接收数据编码格式
        public Encoding encodingType = Encoding.Default;

        //16进制读取数据
        public bool readToHex = false;

        //16进制写出数据
        public bool writeToHex = false;

        //结尾拼接换行符
        public bool lastAdd0A = false;

        //结尾拼接回车符
        public bool lastAdd0D = false;

        //客户端Map<ipString格式,客户端通道>
        Dictionary<string, IChannel> clientMap = new Dictionary<string, IChannel>();

        #endregion

        #region netty属性

        // 客户端启动引导
        public ServerBootstrap bootstrap;

        // 主线程组(处理客户端连接)
        public IEventLoopGroup bossGroup;

        // 工作线程组(处理通道的读写操作)
        public IEventLoopGroup workerGroup;

        // 绑定通道(可以通过该对象关闭通讯)
        public IChannel boundChannel;

        // true单主线程 false 主从线程
        public bool isAlone;

        #endregion

        #region 委托属性

        //客户端上下线回调(上线时status=true,下线时status=false)
        //声明委托
        public delegate void Delegate_ONOFFStatus(string ipStr, bool status);
        //设置委托对象
        private event Delegate_ONOFFStatus delegate_ONOFFStatus;
        //通过公有方法设置委托,同一个方法重复委托,必须先-=再+=
        public void SetDelegate_ONOFFStatus(Delegate_ONOFFStatus function)
        {
            try
            {
                delegate_ONOFFStatus -= function;
            }
            catch { }
            delegate_ONOFFStatus += function;
        }
        //移除委托
        public void DelDelegate_ONOFFStatus()
        {
            try
            {
                delegate_ONOFFStatus = null;
            }
            catch { }
        }

        //服务接收消息回调
        //声明委托
        public delegate void Delegate_ReadMsg(string ipStr, string msg);
        //设置委托对象
        private event Delegate_ReadMsg delegate_ReadMsg;
        //通过公有方法设置委托,同一个方法重复委托,必须先-=再+=
        public void SetDelegate_ReadMsg(Delegate_ReadMsg function)
        {
            try
            {
                delegate_ReadMsg -= function;
            }
            catch { }
            delegate_ReadMsg += function;
        }
        //移除委托
        public void DelDelegate_ReadMsg()
        {
            try
            {
                delegate_ReadMsg = null;
            }
            catch { }
        }

        //服务发送消息回调
        //声明委托
        public delegate void Delegate_SendMsg(string ipStr, string msg);
        //设置委托对象
        private event Delegate_SendMsg delegate_SendMsg;
        //通过公有方法设置委托,同一个方法重复委托,必须先-=再+=
        public void SetDelegate_SendMsg(Delegate_SendMsg function)
        {
            try
            {
                delegate_SendMsg -= function;
            }
            catch { }
            delegate_SendMsg += function;
        }
        //移除委托
        public void DelDelegate_SendMsg()
        {
            try
            {
                delegate_SendMsg = null;
            }
            catch { }
        }

        #endregion

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <param name="port">端口</param>
        /// <param name="encodingType">收发数据编码格式,例:Encoding.UTF8</param>
        /// <param name="isAlone">true 独立线程/false 主从线程</param>
        /// <returns>true启动成功,false启动失败</returns>
        public bool Start(int port, Encoding encodingType, bool isAlone = true)
        {
            try
            {
                //请先初始化nettyServer服务 || 服务已启动中 ,不能重复启动
                if (runStatus)
                    return false;

                //虽然已经停止了服务,但是还是尝试再次关闭(防止出现问题)
                Stop();

                //设置参数
                if (encodingType != null)
                    this.encodingType = encodingType;
                this.port = port;
                this.isAlone = isAlone;

                //声明一个服务端Bootstrap，启动引导
                //通过链式的方式组装需要的参数
                bootstrap = new ServerBootstrap();

                // 主工作线程组，设置为1个线程(用于处理接收客户端连接等)
                bossGroup = new MultithreadEventLoopGroup(1);

                if (isAlone)
                {
                    //主线程
                    bootstrap.Group(bossGroup);
                }
                else
                {
                    // 工作线程组，默认为内核数*2的线程数(用于处理通道的读写操作)
                    workerGroup = new MultithreadEventLoopGroup();
                    bootstrap.Group(bossGroup, workerGroup);
                }

                //Option的设置作用于每个新建立的channel.设置TCP链接中的一些参数
                //ChildOption的设置应用于已经连接上的channel.设置TCP链接中的一些参数

                //设置通道模式为TcpServerSocketChannel(TCP协议) TcpServerChannel(UDP协议)
                bootstrap.Channel<TcpServerSocketChannel>();
                //半连接队列上限
                bootstrap.Option(ChannelOption.SoBacklog, 20)
                //保存长连接
                .ChildOption(ChannelOption.SoKeepalive, true)
                //取消延迟发送(追求高实时性)
                .ChildOption(ChannelOption.TcpNodelay, true)
                //端口复用
                .ChildOption(ChannelOption.SoReuseaddr, true)
                //ByteBuf的分配器(重用缓冲器)大小
                .Option(ChannelOption.Allocator, UnpooledByteBufferAllocator.Default)
                //接收字符串的长度
                .Option(ChannelOption.RcvbufAllocator, new FixedRecvByteBufAllocator(1024 * 8))
                .ChildHandler(new ActionChannelInitializer<ISocketChannel>(channel =>
                {
                    //首先创建了一个管道.
                    IChannelPipeline pipeline = channel.Pipeline;
                    //给管道添加了一个服务端的业务handler
                    pipeline.AddLast(new BaseServerHandler(this));
                }));

                //标志为已启动
                runStatus = true;

                //绑定端口
                Bind();

                return true;
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,启动失败:{e.Message}\r\n{e.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// 绑定
        /// </summary>
        public async void Bind()
        {
            try
            {
                //IPAddress.Parse(serverIp), 不指定服务的ip地址
                boundChannel = await bootstrap.BindAsync(port);
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,绑定端口失败:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 关闭服务
        /// </summary>
        public bool Stop()
        {
            try
            {
                try
                {
                    if (clientMap != null && clientMap.Values.Count > 0)
                    {
                        foreach (var item in clientMap.Values)
                        {
                            //关闭每个客户端连接
                            item.CloseAsync();
                        }
                    }

                    boundChannel?.CloseAsync();
                    bossGroup?.ShutdownGracefullyAsync(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1));
                    if (!isAlone)
                        workerGroup?.ShutdownGracefullyAsync(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1));
                }
                catch { }

                //清空客户端通道
                clientMap.Clear();

                //更新状态 运行状态
                runStatus = false;

                return true;
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,停止失败:{e.Message}\r\n{e.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// 接受消息
        /// </summary>
        /// <param name="ipStr">ip地址str格式</param>
        /// <param name="buffer">消息内容</param>
        public void ReadMsg(string ipStr, IByteBuffer buffer)
        {
            try
            {
                if (!clientMap.Keys.Contains(ipStr))
                    return;

                string msg = "";

                //接受的数据16进制格式处理
                if (readToHex)
                {
                    byte[] tempByte = new byte[buffer.ReadableBytes];
                    buffer.ReadBytes(tempByte);
                    //直接显示16进制数据
                    msg = BitConverter.ToString(tempByte);
                    //清除 -
                    msg = msg.Replace("-", " ");
                }
                else
                {
                    //16进制数据转str
                    msg = buffer.ToString(encodingType);
                }

                msg = msg.Trim();
                if (msg == "")
                    return;
                //调用委托
                if (delegate_ReadMsg != null)
                {
                    delegate_ReadMsg(ipStr, msg);
                }
                    
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,接受消息异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="ipStr">接收的客户端的ip地址str格式</param>
        /// <param name="msg">发送的消息</param>
        public void SendMsg(string ipStr, string msg)
        {
            try
            {
                if (!clientMap.Keys.Contains(ipStr))
                    return;

                //初始化消息byte数组
                byte[] messageBytes = new byte[1];

                if (writeToHex)
                {
                    //拼接换行与回车
                    if (lastAdd0A)
                    {
                        msg += " 0A";
                    }
                    if (lastAdd0D)
                    {
                        msg += " 0D";
                    }

                    string[] strSplit = msg.Split('-', ' ');

                    messageBytes = new byte[strSplit.Length];

                    for (int i = 0; i < strSplit.Length; i++)
                        messageBytes[i] = byte.Parse(strSplit[i], System.Globalization.NumberStyles.AllowHexSpecifier);

                }
                else
                {
                    //拼接换行与回车
                    if (lastAdd0A)
                        msg += "\x0A";
                    if (lastAdd0D)
                        msg += "\x0D";

                    messageBytes = encodingType.GetBytes(msg);
                }

                //将发送数据转发给委托(常规情况下只用于串口配置时的监听中查看)
                if (delegate_SendMsg != null)
                {
                    delegate_SendMsg(ipStr, msg);
                }

                IByteBuffer initialMessage = Unpooled.Buffer(messageBytes.Length);
                //发送消息
                initialMessage.WriteBytes(messageBytes);
                clientMap[ipStr].WriteAndFlushAsync(initialMessage);
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,发送消息异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 群发消息
        /// </summary>
        /// <param name="msg">发送的消息</param>
        public void SendAllMsg(string msg)
        {
            try
            {
                if (clientMap.Count == 0)
                    return;
                foreach (var tempChannel in clientMap.Values)
                {
                    //初始化消息byte数组
                    byte[] messageBytes = new byte[1];

                    if (writeToHex)
                    {
                        //拼接换行与回车
                        if (lastAdd0A)
                        {
                            msg += " 0A";
                        }
                        if (lastAdd0D)
                        {
                            msg += " 0D";
                        }

                        string[] strSplit = msg.Split('-', ' ');

                        messageBytes = new byte[strSplit.Length];

                        for (int i = 0; i < strSplit.Length; i++)
                            messageBytes[i] = byte.Parse(strSplit[i], System.Globalization.NumberStyles.AllowHexSpecifier);

                    }
                    else
                    {
                        //拼接换行与回车
                        if (lastAdd0A)
                            msg += "\x0A";
                        if (lastAdd0D)
                            msg += "\x0D";

                        messageBytes = encodingType.GetBytes(msg);
                    }

                    //将发送数据转发给委托(常规情况下只用于串口配置时的监听中查看)
                    if (delegate_SendMsg != null)
                    {
                        delegate_SendMsg("", msg);
                    }

                    //处理消息
                    IByteBuffer initialMessage = Unpooled.Buffer(messageBytes.Length);
                    initialMessage.WriteBytes(messageBytes);
                    //发送消息
                    tempChannel.WriteAndFlushAsync(initialMessage);
                }
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,发送消息异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="ipStr">ip地址str格式</param>
        /// <param name="channel">通道,上线时才有</param>
        /// <param name="status">上下线状态</param>
        public void ONOFFLine(string ipStr, IChannel channel, bool status)
        {
            try
            {
                //移除相同ip的通道
                if (clientMap.Keys.Contains(ipStr))
                {
                    clientMap.Remove(ipStr);
                }
                //上线的话将新通道添加进map
                if (status)
                    clientMap.Add(ipStr, channel);
                //调用上下线委托
                if (delegate_ONOFFStatus != null)
                    delegate_ONOFFStatus(ipStr, status);
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty服务端,上下线异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

    }

    /// <summary>
    /// 服务端通道操作类
    /// </summary>
    public class BaseServerHandler : ChannelHandlerAdapter
    {

        //服务对象
        private BaseNettyTCPServer baseEntityServer;

        /// <summary>
        /// 初始化方法
        /// </summary>
        public BaseServerHandler(BaseNettyTCPServer baseEntityServer)
        {
            this.baseEntityServer = baseEntityServer;
        }

        //标注一个channel handler可以被多个channel安全地共享。
        public override bool IsSharable => true;

        //  重写基类的方法，当消息到达时触发，这里收到消息后，在控制台输出收到的内容，并原样返回了客户端
        public override void ChannelRead(IChannelHandlerContext context, object message)
        {
            if (message is IByteBuffer)
            {
                //消息转发处理方法
                baseEntityServer.ReadMsg(BaseServerHandler.GetChannelIpStr(context.Channel), (IByteBuffer)message);
            }
        }

        // 输出到客户端，也可以在上面的方法中直接调用WriteAndFlushAsync方法直接输出
        public override void ChannelReadComplete(IChannelHandlerContext context) => context.Flush();

        //捕获 异常，并输出到控制台后断开链接，提示：客户端意外断开链接，也会触发
        public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
        {
            //下线
            baseEntityServer.ONOFFLine(BaseServerHandler.GetChannelIpStr(context.Channel), null, false);
            context.CloseAsync();
        }

        //客户端连接上服务端时
        public override void HandlerAdded(IChannelHandlerContext context)
        {
            base.HandlerAdded(context);
        }

        //客户端下线断线时
        public override void HandlerRemoved(IChannelHandlerContext context)
        {
            base.HandlerRemoved(context);
        }

        //服务器监听到客户端活动时
        public override void ChannelActive(IChannelHandlerContext context)
        {
            //上线
            baseEntityServer.ONOFFLine(BaseServerHandler.GetChannelIpStr(context.Channel), context.Channel, true);
            base.ChannelActive(context);
        }

        //服务器监听到客户端不活动时
        public override void ChannelInactive(IChannelHandlerContext context)
        {
            //下线
            baseEntityServer.ONOFFLine(BaseServerHandler.GetChannelIpStr(context.Channel), null, false); ;
            base.ChannelInactive(context);
        }

        /// <summary>
        /// 获取ip地址的 四位格式
        /// </summary>
        public static string GetChannelIpStr(IChannel channel)
        {
            try
            {
                string temp = ((IPEndPoint)channel.RemoteAddress).Address.ToString();
                return temp.Substring(temp.LastIndexOf(":") + 1);
            }
            catch
            {
                return "0.0.0.0";
            }
        }

    }
}

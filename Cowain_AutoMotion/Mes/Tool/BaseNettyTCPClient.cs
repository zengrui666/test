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
using System.Threading;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 简单版本Netty客户端
    /// 单例模式
    /// 一个客户端一个类
    /// (如需多个客户端,复制该类定义一个新的类名)
    /// </summary>
    public class BaseNettyTCPClient
    {
        //定时重连线程
        Thread thread_reconnection;

        #region 基础属性

        public string key;

        //启动状态,启动后不允许重复启动
        public bool runStatus;

        //链接状态 true上线 false掉线
        public bool linkStatus;

        // 连接的服务端ip
        public string ipStr;

        // 连接的服务端端口
        public int port;

        // 是否掉线重连
        public bool reconnection;

        //16进制读取数据
        public bool readToHex = false;

        //16进制写出数据
        public bool writeToHex = false;

        //结尾拼接换行符
        public bool lastAdd0A = false;

        //结尾拼接回车符
        public bool lastAdd0D = false;

        //发送数据/接收数据编码格式
        public Encoding encodingType = Encoding.Default;

        #endregion

        #region netty属性

        // 客户端启动引导
        public Bootstrap bootstrap;

        // 主线程组(处理客户端连接)
        public IEventLoopGroup bossGroup;

        // 绑定通道(可以通过该对象关闭通讯)
        public IChannel clientChannel;

        #endregion

        #region 委托属性

        //客户端上下线回调(上线时status=true,下线时status=false)
        //声明委托
        public delegate void Delegate_ONOFFStatus(string key,bool status);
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
        public delegate void Delegate_ReadMsg(string key,string msg);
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
        #endregion

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <param name="ipStr">ip地址</param>
        /// <param name="port">端口</param>
        /// <param name="reconnection">掉线重连</param>
        /// <param name="encodingType">数据编码格式,传递null则默认为Encoding.Default</param>
        /// <returns>true启动成功,false启动失败</returns>
        public bool Start(string ipStr, int port, bool reconnection, Encoding encodingType)
        {
            try
            {
                //请先初始化nettyClient服务 || 服务已在启动中 ,不能重复启动
                if (runStatus)
                    return false;

                //虽然已经停止了服务,但是还是尝试再次关闭(防止出现问题)
                Stop();

                //设置参数
                if (encodingType != null)
                    this.encodingType = encodingType;
                this.ipStr = ipStr;
                this.port = port;
                this.reconnection = reconnection;

                //设置服务参数
                // 主工作线程组，设置为1个线程(用于处理接收客户端连接等)
                bossGroup = new MultithreadEventLoopGroup(1);

                //声明一个服务端Bootstrap，启动引导
                //通过链式的方式组装需要的参数
                bootstrap = new Bootstrap();

                //设置工作线程
                bootstrap.Group(bossGroup)
                    //设置通道模式
                    .Channel<TcpSocketChannel>()
                    //取消延迟发送(追求高实时性)
                    .Option(ChannelOption.TcpNodelay, true)
                    //保存长连接
                    .Option(ChannelOption.SoKeepalive, true)
                    //ByteBuf的分配器(重用缓冲器)大小
                    .Option(ChannelOption.Allocator, UnpooledByteBufferAllocator.Default)
                    //接收字符串的长度
                    .Option(ChannelOption.RcvbufAllocator, new FixedRecvByteBufAllocator(1024 * 8))
                    .Handler(new ActionChannelInitializer<ISocketChannel>(channel =>
                    {
                        //首先创建了一个管道.
                        IChannelPipeline pipeline = channel.Pipeline;
                        //给管道添加了一个客户端的业务handler
                        pipeline.AddLast(new BaseClientHandler(this));
                    }));

                //标志为已启动
                runStatus = true;

                //链接服务
                this.Connnection(true);

                //启动掉线重连线程
                if (reconnection)
                {
                    thread_reconnection = new Thread(Thread_ClientReconnection);
                    thread_reconnection.IsBackground = true;
                    thread_reconnection.Start();
                }

                return true;
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,启动失败:{e.Message}\r\n{e.StackTrace}");
                return false;
            }
        }
        /// <summary>
        /// 关闭服务
        /// </summary>
        public void Stop()
        {
            try
            {
                //停止定时重连任务
                try
                {
                    
                    if (thread_reconnection != null)
                    {
                        thread_reconnection.Abort();
                        thread_reconnection.DisableComObjectEagerCleanup();
                    }
                        
                }
                catch (Exception e)
                {
                    //log.Warn($"简单Netty客户端,关闭定时重连任务时出现异常:{e.Message}");
                }

                try
                {
                    if (clientChannel != null)
                        clientChannel.CloseAsync();
                }
                catch { }

                Thread.Sleep(200);

                try
                {
                    if (bossGroup != null)
                        bossGroup.ShutdownGracefullyAsync(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1));
                }
                catch { }

                //更新状态 运行状态,链接状态
                runStatus = false;
                linkStatus = false;

            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,停止失败:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 连接服务端
        /// </summary>
        public async void Connnection(bool showErrorLog = false)
        {
            try
            {
                if (runStatus && !linkStatus)
                {
                    //链接服务端
                    await bootstrap.ConnectAsync(IPAddress.Parse(ipStr), port);
                }
            }
            catch (Exception e)
            {
                //输出系统级别日志
                //log.Warn($"简单Netty客户端,链接失败:{e.Message}\r\n{e.StackTrace}");
                if (showErrorLog)
                {
                    //输出链接失败自定义日志
                }
            }
        }

        /// <summary>
        /// 线程_定时重连客户端
        /// 延时5秒启动,5秒间隔
        /// 启动服务时启动任务
        /// 关闭服务时停止任务
        /// </summary>
        public void Thread_ClientReconnection()
        {
            try
            {
                Thread.Sleep(3000);
                while (true)
                {
                    //运行状态为true
                    if (runStatus)
                    {
                        //ping下网络看看网络通不通,网络不通并且链接状态还为true则将链接状态修改为false
                        if (linkStatus && !InternetTool.PingNetAddress(ipStr))
                        {
                            //触发下线委托
                            ONOFFLine(null, false);
                        }
                        //链接状态为false,触发重新链接服务
                        if (!linkStatus)
                        {
                            Connnection(false);
                        }
                    }
                    Thread.Sleep(5000);
                }
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,任务_定时重连异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 接受消息
        /// </summary>
        /// <param name="msg">接受的消息</param>
        public void ReadMsg(IByteBuffer buffer)
        {
            try
            {
                if (clientChannel == null)
                    return;

                //接收到消息触发后，等待30毫秒 再去读取 buffer 内的数据
                Thread.Sleep(30);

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
                    delegate_ReadMsg(key,msg);
                }
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,接受消息异常:{e.Message}\r\n{e.StackTrace}");
            }

        }

        /// <summary>
        /// 发送消息
        /// </summary>
        public void SendMsg(string msg)
        {
            try
            {
                if (clientChannel == null)
                    return;

                if (writeToHex)
                {
                    string[] strSplit = msg.Split('-', ' ');

                    byte[] bytTemp2 = new byte[strSplit.Length];

                    for (int i = 0; i < strSplit.Length; i++)
                        bytTemp2[i] = byte.Parse(strSplit[i], System.Globalization.NumberStyles.AllowHexSpecifier);

                    msg = encodingType.GetString(bytTemp2);

                    byte[] bytTemp = new byte[1];
                    //拼接换行与回车
                    if (lastAdd0A)
                    {
                        byte tempB = byte.Parse("0A", System.Globalization.NumberStyles.AllowHexSpecifier);
                        bytTemp[0] = tempB;
                        msg += encodingType.GetString(bytTemp);
                    }
                    if (lastAdd0D)
                    {
                        byte tempB = byte.Parse("0D", System.Globalization.NumberStyles.AllowHexSpecifier);
                        bytTemp[0] = tempB;
                        msg += encodingType.GetString(bytTemp);
                    }
                }
                else
                {
                    //拼接换行与回车
                    if (lastAdd0A)
                        msg += "\x0A";
                    if (lastAdd0D)
                        msg += "\x0D";
                }

                //处理消息
                byte[] messageBytes = encodingType.GetBytes(msg);
                IByteBuffer initialMessage = Unpooled.Buffer(messageBytes.Length);
                //发送消息
                initialMessage.WriteBytes(messageBytes);

                clientChannel.WriteAndFlushAsync(initialMessage);

            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,发送消息异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="channel">通道,上线时才有</param>
        /// <param name="status">上下线状态</param>
        public void ONOFFLine(IChannel channel, bool status)
        {
            try
            {
                if (status)
                {
                    //上线
                    clientChannel = channel;
                }
                else
                {
                    //下线
                    clientChannel = null;
                }
                //设置链接状态
                linkStatus = status;
                //调用委托
                if (delegate_ONOFFStatus != null)
                    delegate_ONOFFStatus(key,status);
            }
            catch (Exception e)
            {
                //log.Error($"简单Netty客户端,上下线异常:{e.Message}\r\n{e.StackTrace}");
            }
        }

    }

    /// <summary>
    /// 客户端通道操作类
    /// </summary>
    public class BaseClientHandler : ChannelHandlerAdapter
    {

        //服务对象
        private BaseNettyTCPClient baseEntityClient;

        /// <summary>
        /// 构造方法
        /// </summary>
        public BaseClientHandler(BaseNettyTCPClient baseEntityClient) 
        {
            this.baseEntityClient = baseEntityClient;
        }

        //标注一个channel handler可以被多个channel安全地共享。
        public bool IsSharable = true; 

        //  重写基类的方法，当消息到达时触发，这里收到消息后，在控制台输出收到的内容，并原样返回了客户端
        public override void ChannelRead(IChannelHandlerContext context, object message)
        {
            if (message is IByteBuffer)
            {
                //消息转发处理方法
                baseEntityClient.ReadMsg((IByteBuffer)message);
            }
        }

        // 输出到客户端，也可以在上面的方法中直接调用WriteAndFlushAsync方法直接输出
        public override void ChannelReadComplete(IChannelHandlerContext context) { context.Flush(); }

        //捕获 异常，并输出到控制台后断开链接，提示：客户端意外断开链接，也会触发
        public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
        {
            //下线
            baseEntityClient.ONOFFLine(null, false);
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
            baseEntityClient.ONOFFLine(context.Channel, true);
            base.ChannelActive(context);
        }

        //服务器监听到客户端不活动时
        public override void ChannelInactive(IChannelHandlerContext context)
        {
            //下线
            baseEntityClient.ONOFFLine(null, false);
            base.ChannelInactive(context);
        }

    }
}

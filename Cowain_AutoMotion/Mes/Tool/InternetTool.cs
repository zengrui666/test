using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 联网工具类
    /// </summary>
    public class InternetTool
    {

        /// <summary>
        /// ping 具体的网址/IP看能否ping通
        /// </summary>
        /// <param name="strNetAdd">ip地址,不能加端口</param>
        /// <returns>true 能通,false 不通</returns>
        public static bool PingNetAddress(string strNetAdd)
        {
            Ping ping = new Ping();
            try
            {
                PingReply pr = ping.Send(strNetAdd, 2000);
                if (pr.Status == IPStatus.Success)
                {
                    return true;
                }
                else if (pr.Status == IPStatus.TimedOut)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 检测端口是否打开
        /// </summary>
        /// <param name="ip">ip地址</param>
        /// <param name="port">端口</param>
        /// <returns>true ip与端口存在</returns>
        public static bool TcpClientCheck(string ip, int port)
        {
            TcpClient tcp = null;
            try
            {
                IPAddress ipa = IPAddress.Parse(ip);
                IPEndPoint point = new IPEndPoint(ipa, port);

                tcp = new TcpClient();
                tcp.Connect(point);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (tcp != null)
                {
                    tcp.Close();
                }
            }
        }

        /// <summary>
        /// 检测端口是否打开
        /// </summary>
        /// <param name="ip">ip地址</param>
        /// <param name="port">端口</param>
        /// <returns>true ip与端口存在</returns>
        public static bool SocketCheck(string ip, int port)
        {
            Socket sock = null;

            try
            {
                IPAddress ipa = IPAddress.Parse(ip);
                IPEndPoint point = new IPEndPoint(ipa, port);
                sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                sock.Connect(point);
                return true;
            }
            catch (SocketException ex)
            {
                return false;
            }
            finally
            {
                if (sock != null)
                {
                    sock.Close();
                    sock.Dispose();
                }
            }
        }

    }
}

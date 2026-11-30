using Cowain_AutoMotion.FormView._4弹窗;
using HslCommunication.Core.IMessage;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows.Forms;
using static Cowain_AutoMotion.PopUpFroms;
using static Cowain_AutoMotion.PopUpFroms.FormInfors;

namespace Cowain_AutoMotion
{
    public class PopUpFroms
    {
        public  PopUpFroms(Form parentfrom)
        {
            this.Parentfrom = parentfrom;
            GetEvents = new Thread(GetEventsLoop);
            GetEvents.Priority = ThreadPriority.BelowNormal;
            GetEvents.IsBackground = true;
        }

        public PopUpFroms(UInt16 evetMaxBuf,  Form parentfrom)
        {
            this.evetMaxBuf = evetMaxBuf;
            this.Parentfrom = parentfrom;
            GetEvents = new Thread(GetEventsLoop);
            GetEvents.Priority = ThreadPriority.BelowNormal;
            GetEvents.IsBackground = true;
        }

        public void FormShowAction(FormInfors transfer)
        {
            if (queueformEvents.Count > evetMaxBuf)
            {
                queueformEvents = new ConcurrentQueue<FormInfors>();
            }
            queueformEvents.Enqueue(transfer);
        }

        public void PopUpFromsStart()
        {
            queueformEvents = new ConcurrentQueue<FormInfors>();
            if (GetEvents.ThreadState==(ThreadState.Unstarted|ThreadState.Background))
                GetEvents.Start();
        }
        public void GetEventsLoop()
        {
            while(true)
            {
                Thread.Sleep(10);
                if (queueformEvents.Count <= 0)
                {
                    continue;
                }
                FormInfors Item;
                queueformEvents.TryDequeue(out Item);
                ShowUIEventproceed(Item);
            }
        }
        public void ShowUIEventproceed(FormInfors transferInfo) 
        {
            Parentfrom.Invoke((MethodInvoker)delegate
            {
                if (!keyValueForms.ContainsKey(transferInfo.deviceType))
                {
                    keyValueForms.Add(transferInfo.deviceType, transferInfo);
                }
                else
                {
                    keyValueForms[transferInfo.deviceType].details = transferInfo.details;
                }
                if (keyValueForms[transferInfo.deviceType].form == null 
                || keyValueForms[transferInfo.deviceType].form.IsDisposed)
                {
                    keyValueForms[transferInfo.deviceType].NewOneFrom();
                }
                else
                {
                    keyValueForms[transferInfo.deviceType].UpInfo();
                }
            });
        }
        public class FormInfors
        {
            public string deviceType { get;}

            public object details { get; set; }

            public Form form { get; set; }

            public delegate void UpDateInfo(Form form, object e);

            public UpDateInfo upDateInfo;

            public delegate Form newFrom(object e);

            public newFrom NewFrom;

            public FormInfors(string deviceType, object details, newFrom @NewFrom, UpDateInfo @upDateInfo)
            {
                this.deviceType = deviceType;
                this.details = details;
                this.NewFrom += @NewFrom;
                this.upDateInfo = @upDateInfo;
            }

            public void SetDelegate_newFrom(newFrom function)
            {
                try { NewFrom -= function; } catch { }
                NewFrom += function;
            }
            public Form NewOneFrom()
            {
                form = NewFrom?.Invoke(details);
                form?.Show();
                return form;
            }
            public void SetDelegate_UpDateInfo(UpDateInfo upDateInfo)
            {
                try { this.upDateInfo -= upDateInfo; } catch { }
                this.upDateInfo += upDateInfo;
            }

            public void UpInfo()
            {
                upDateInfo?.BeginInvoke(form, details,null,null);
            }
        }

        readonly Form Parentfrom;

        Thread GetEvents;
        UInt16 evetMaxBuf = 16;

        Dictionary<string, FormInfors> keyValueForms = new Dictionary<string, FormInfors>();

        ConcurrentQueue<FormInfors> queueformEvents = new ConcurrentQueue<FormInfors>();
    }
}

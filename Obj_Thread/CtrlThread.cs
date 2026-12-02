using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Obj_Thread
{
    public class CtrlThread
    {
        private Thread th;
        private bool mbStopThread = false;
        private int mintDelayTime = 1;
        private string mstrThName = "";
        private ManualResetEvent _pauseEvent = new ManualResetEvent(false);

        public void Start(int nDelayTime, string strName = "")
        {
            this.mstrThName = strName;
            if (th == null)
            {
                mintDelayTime = nDelayTime;
                try
                {
                    this.th = new Thread(new ThreadStart(this.Th1Process));
                    this.th.Start();
                }
                catch
                {
                }
            }
            else if (th.IsAlive == false)
            {
                mintDelayTime = nDelayTime;
                try
                {
                    this.th = new Thread(new ThreadStart(this.Th1Process));
                    this.th.Start();
                }
                catch
                {
                }
            }
        }
        public void Pause()
        {
            if (this.th != null)
            {
                _pauseEvent.Reset();
            }
        }
        public void Resume()
        {
            if (this.th != null)
            {
                _pauseEvent.Set();
            }
        }

        public void Stop()
        {
            if (this.th != null)
            {
                this.mbStopThread = true;
                this.th.Abort();
                this.th = null;
            }
            this.mbStopThread = false;
        }

        public virtual void Run()
        {
        }

        private void Th1Process()
        {
            while (mbStopThread == false)
            {
                Run();
                System.Threading.Thread.Sleep(mintDelayTime);
            }
            this.th = null;
        }
    }
}

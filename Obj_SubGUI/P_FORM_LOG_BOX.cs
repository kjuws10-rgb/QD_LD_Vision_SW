using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Obj_Log;

namespace Obj_SubGUI
{
    public partial class P_FORM_LOG_BOX : Form
    {
        private CTxt oTxt = new CTxt(LOG_TXT.EventLog);
        private Queue<string> mqMsg = new Queue<string>();

        public P_FORM_LOG_BOX(Color backColor, Color foreColor)
        {
            InitializeComponent();
            this.lbLogBox.BackColor = backColor;
            this.lbLogBox.ForeColor = foreColor;
            this.timer.Enabled = true;
        }

        public void OnClicked(object sender, EventArgs e)
        {
            Type type = sender.GetType();
            switch (type.Name)
            { 
                case "Button":
                    Button b = (Button)sender;
                    LogSet("On Event : " + b.Name + " Clicked");
                    break;

                case "CheckBox":
                    CheckBox cb = (CheckBox)sender;
                    LogSet("On Event : " + cb.Name + " Clicked");
                    break;
            }
        }

        public void LogSet(string s)
        {
            this.oTxt.LogSet(LOG_TXT.EventLog, s);
            this.mqMsg.Enqueue(s);
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (mqMsg.Count > 0)
            {
                this.lbLogBox.Items.Add(mqMsg.Dequeue());
                this.lbLogBox.SelectedIndex = this.lbLogBox.Items.Count - 1;
            }
        }
    }
}

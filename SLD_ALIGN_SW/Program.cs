using System;
using System.Windows.Forms;
using Obj_Global;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var settings = new P_FORM_INIT_SETTING())
            {
                if (settings.ShowDialog() != DialogResult.OK)
                    return;

                CVar.PathVariable.SimulationMode = settings.SimMode;
                try
                {
                    CheckVisionRuntime();
                }
                catch (Exception ex)
                {
                    string reason = "HALCON 13 x64 런타임과 라이선스, EasyAlign 및 VC++ 2010 x64 설치를 확인하세요."
                        + Environment.NewLine + ex.GetBaseException().Message;
                    if (settings.SimMode)
                        Application.Run(new TestImagePreview(reason));
                    else
                        MessageBox.Show(reason, "장비 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Application.Run(new FORM_MAIN(settings));
            }
        }

        // Keep native loading outside Main so a missing DLL can be reported before any device I/O.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void CheckVisionRuntime()
        {
            HalconDotNet.HObject image;
            HalconDotNet.HOperatorSet.GenEmptyObj(out image);
            image.Dispose();
            System.Reflection.Assembly.Load("EasyAlign");
        }
    }
}

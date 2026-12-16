using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SLD_ALIGN_SW
{
    // A read-only view of the bundled BMPs. No equipment or inspection objects are constructed.
    internal sealed class TestImagePreview : Form
    {
        public TestImagePreview(string reason)
        {
            Text = "QD LD Vision | 테스트 이미지 미리보기";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1080, 780);
            MinimumSize = new Size(720, 500);
            BackColor = Color.FromArgb(28, 36, 50);
            ForeColor = Color.White;
            Font = new Font("맑은 고딕", 10);
            Padding = new Padding(12);

            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            for (int i = 0; i < 2; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            }
            for (int i = 0; i < 4; i++)
                grid.Controls.Add(CreateView(i + 1), i % 2, i / 2);

            Controls.Add(grid);
            Controls.Add(new Label
            {
                Dock = DockStyle.Top, AutoSize = true, MaximumSize = new Size(680, 0),
                Padding = new Padding(4, 0, 4, 10), ForeColor = Color.Wheat,
                Text = "이미지 미리보기 전용입니다. 장비 연결, 마크 검출, 정렬 계산은 실행하지 않습니다."
                    + Environment.NewLine + reason
            });
        }

        private static Control CreateView(int number)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14, 20, 30) };
            var title = new Label { Dock = DockStyle.Top, Height = 32, TextAlign = ContentAlignment.MiddleLeft };
            title.Text = "  Camera " + number;
            string directory = Path.Combine(Application.StartupPath, "TestImage", "Camera" + number);
            try
            {
                string file = Directory.EnumerateFiles(directory, "*.bmp").OrderBy(path => path).FirstOrDefault();
                if (file == null)
                    throw new FileNotFoundException("BMP 파일이 없습니다.");

                var picture = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
                using (var source = Image.FromFile(file))
                    picture.Image = new Bitmap(source);
                picture.Disposed += (sender, args) => picture.Image.Dispose();
                title.Text += "     " + Path.GetFileName(file) + "     " + picture.Image.Width + " × " + picture.Image.Height;
                panel.Controls.Add(picture);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is OutOfMemoryException)
            {
                title.Text += "     이미지를 열 수 없습니다. " + ex.Message;
            }
            panel.Controls.Add(title);
            return panel;
        }
    }
}

using MemoryApi;

namespace CSModify
{
    public partial class MainForm : Form
    {
        ReadWrite rw = new ReadWrite();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            
            rw.Start();

            textboxNightvision.Text = rw.write_bright.ToString();

        }

        private async void ckboxThirdperson_CheckedChanged(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                rw.btn_thirdperson = ckboxThirdperson.Checked;
            });
        }

        private async void ckboxNightvision_CheckedChanged(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                rw.btn_nightvision = ckboxNightvision.Checked;
            });
        }

        private async void textboxNightvision_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textboxNightvision.Text, out int bright))
            {
                if (bright > 255) bright = 255;
                if (bright < 0) bright = 0;
            }
            else
            {
                bright = 110;
            }
            await Task.Run(() => rw.write_bright = bright);
            textboxNightvision.Text = bright.ToString();
        }
    }
}

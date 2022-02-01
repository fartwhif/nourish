

//using System.Windows.Forms;

namespace nourish.tris
{
    public class Options //: Form
    {
        public class OptionSettings
        {
            public bool Hold = true;
            public bool Music = true;
            public bool Preview = true;
            public bool PreWaste = false;
        }
        // private void button1_Click(object sender, EventArgs e)
        // {
        //     OK = true;
        //     this.Close();
        // }
        //private bool OK = false;
        // public OptionSettings ShowOptions(OptionSettings res)
        // {
        //     cbPreWaste.Checked = res.PreWaste;
        //     cbHold.Checked = res.Hold;
        //     cbPreview.Checked = res.Preview;
        //     cbMusic.Checked = res.Music;
        //     this.ShowDialog();
        //     while (!OK)
        //     {
        //         Thread.Sleep(50);
        //         Application.DoEvents();
        //     }
        //     var t = new OptionSettings();
        //     t.PreWaste = cbPreWaste.Checked;
        //     t.Hold = cbHold.Checked;
        //     t.Preview = cbPreview.Checked;
        //     t.Music = cbMusic.Checked;
        //     return t;
        // }

        // private void Options_FormClosing(object sender, FormClosingEventArgs e)
        // {
        //     OK = true;
        // }
    }
}
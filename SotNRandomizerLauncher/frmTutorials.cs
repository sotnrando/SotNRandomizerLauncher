using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    public partial class frmTutorials : LauncherWindow
    {
        public frmTutorials()
        {
            InitializeComponent();
        }

        private void lblTutorialDescription_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblRandoTutorial);
        }

        void ChangeTutorialTab(Label tutorialLabel)
        {
            HideAllPictures();
            foreach (Label label in this.Children.OfType<Label>())
            {
                if (label is LinkLabel || label.Tag != null) continue;
                if(label != tutorialLabel)
                {
                    label.Hide();
                }
                else
                {
                    label.Show();
                }
            }
        }

        void HideAllLabels()
        {
            foreach (Label label in this.Children.OfType<Label>())
            {
                if (label is LinkLabel || label.Tag != null) continue;
                label.Hide();
            }
        }

        void HideAllPictures()
        {
            foreach (PictureBox pbox in this.Children.OfType<PictureBox>())
            {
                pbox.Hide();
            }
        }

        void ChangeTutorialTabToPicture(PictureBox tutorialBox)
        {
            HideAllLabels();
            foreach (PictureBox pbox in this.Children.OfType<PictureBox>())
            {
                if (pbox != tutorialBox)
                {
                    pbox.Hide();
                }
                else
                {
                    pbox.Show();
                }
            }
        }

        void SetTutorialColor(Button btnLabel)
        {
            foreach (Button btn in this.Children.OfType<Button>())
            {
                if (btn.Tag == null || btn.Tag.ToString() != "btn") continue;
                if (btn != btnLabel)
                {
                    btn.Background = Brushes.Transparent;
                }
                else
                {
                    btn.Background = Brushes.IndianRed;
                }
            }
        }

        private void lblSymphonyRando_LinkClicked(object sender, EventArgs e)
        {
            Platform.OpenUrl("https://www.symphonyrando.fun/");
        }

        private void btnLauncher_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblTutorialDescription);
        }

        private void btnPresetsTutorial_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblPresetsTutorial);
        }

        private void btnLongLibraryDiscord_Click(object sender, EventArgs e)
        {
            Platform.OpenUrl("https://discord.gg/mNQ5Ye9juf");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblRandomizer_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblRandoTutorial);
            SetTutorialColor(lblRandomizer);
        }

        private void lblLauncher_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblTutorialDescription);
            SetTutorialColor(lblLauncher);
        }

        private void lblPresets_Click(object sender, EventArgs e)
        {
            ChangeTutorialTab(lblPresetsTutorial);
            SetTutorialColor(lblPresets);
        }

        private void btnAreaRandoTutorial_Click(object sender, EventArgs e)
        {

        }

        public void OpenAreaRandoTutorial()
        {

        }
    }
}

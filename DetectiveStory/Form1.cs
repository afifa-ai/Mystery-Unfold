using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;

namespace DetectiveStory
{
    public partial class detectivegame_Form : Form
    {
        private GameManager gameManager = new GameManager();
        private string name;
        private String gender;
        private Panel previousPanel;

        private List<Evidence> evidenceItems = new List<Evidence>();
        private Puzzle currentPuzzle;
        private string currentRoom;
        private Dictionary<string, bool> roomPuzzleSolved = new Dictionary<string, bool>()
        {
            { "Bedroom", false },
            { "Kitchen", false },
            { "Library", false },
            { "Garden", false }
        };
        public detectivegame_Form()
        {
            InitializeComponent();
            ShowPanel(StartPanel);
            InitializeEvidence();
            PlayIntroSound();
        }
        private void PlayIntroSound()
        {
            try
            {
                SoundPlayer player = new SoundPlayer(@"C:\Users\AL REHMAN LAPTOPS\source\repos\DetectiveStory\audio.wav");
                player.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing sound: " + ex.Message);
            }
        }
        private Panel GetCurrentlyVisiblePanel()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Panel panel && panel.Visible)
                {
                    return panel;
                }
            }
            return null;
        }

        private void InitializeEvidence()
        {
            evidenceItems.Add(new Evidence("Vase", vasePic, vaseInventoryPic, "Living Room"));
            evidenceItems.Add(new Evidence("Bloody Glove", bloodyglovePic, bloodygloveInventoryPic, "Living Room"));
            evidenceItems.Add(new Evidence("Shoe Print", shoeprintPic, shoeprintInventoryPic, "Living Room"));
            evidenceItems.Add(new Evidence("ID Card", idcardPic, idcardInventoryPic, "Living Room"));
            evidenceItems.Add(new Evidence("Car Keys", carkeysPic, carkeysInventoryPic, "Living Room"));
            evidenceItems.Add(new Evidence("Hair Brush",hairbrushPic,hairbrushInventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Torn Will2", will2Pic, will2InventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Broken Family Frame", brokenFamilyPic, brokenfamilyInventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Money", moneyPic,moneyInventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Lipstick Print on Scarf", scarfPic, scarfInventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Code", codePic, codeInventoryPic, "Bed Room"));
            evidenceItems.Add(new Evidence("Half Apple Rotten", rottenapplePic, rottenappleInventoryPic, "Kitchen"));
            evidenceItems.Add(new Evidence("Wine Glass Broke",wineglassPic,wineglassInventoryPic, "Kitchen"));
            evidenceItems.Add(new Evidence("Burnt Appron", appronburntPic, apronburntInventoryPic, "Kitchen"));
            evidenceItems.Add(new Evidence("Knife Rack", kniferackPic, kniferackInventoryPic, "Kitchen"));
            evidenceItems.Add(new Evidence("Pill", PillPic, pillInventoryPic, "Garden"));
            evidenceItems.Add(new Evidence("CCTV Broke", CCTVPic, CCTVInventoryPic, "Garden"));
            evidenceItems.Add(new Evidence("Earing ", earingPic, earingInventoryPic, "Garden"));
            evidenceItems.Add(new Evidence("Gun", gunPic, gunInventoryPic, "Library"));
            evidenceItems.Add(new Evidence("Finger Print", fingerprintPic, fingerprintInventoryPic, "Library"));
            evidenceItems.Add(new Evidence("Will 1", will1Pic, will1InventoryPic, "Library"));
            evidenceItems.Add(new Evidence("Bullet Hole", bulletholePic, bulletHoleInventoryPic, "Library"));
            evidenceItems.Add(new Evidence("Bloody Knife", bloodyKnifePic, knifeInventoryPic, "Library"));
        }

        private void ShowPanel(Panel panelToShow)
        {
            // Hide all main panels
            StartPanel.Visible = false;
            NamePanel.Visible = false;
            GenderPanel.Visible = false;
            GenderPanelFemale.Visible = false;
            GenderPanelMale.Visible = false;


            // Show selected panel
            panelToShow.Visible = true;
            panelToShow.BringToFront();
        }

        private void Office()
        {
            previousPanel = GetCurrentlyVisiblePanel();
            ShowPanel(femaleOfficepanel);
            if(gender == "female")
            {
                femaleofficepic.Visible = true;
                maleOfficePic.Visible = false;
            }
            else
            {
                maleOfficePic.Visible = true;
                femaleofficepic.Visible = false;
            }
        }

        private void HideConvoPictures()
        {
            male_wifePic.Visible = false;
            female_wifePic.Visible = false;
            male_friendPic.Visible = false;
            female_friendPic.Visible = false;
            male_maidPic.Visible = false;
            female_maidPic.Visible = false;
            male_managerPic.Visible = false;
            female_managerPic.Visible = false;
        }

        private void QuitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PlayBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(NamePanel);
        }
        private void FemaleBtn_Click(object sender, EventArgs e)
        {
            name = nameTxt.Text;
            if (!gameManager.CreateDetective(name, "Female"))
            {
                MessageBox.Show("Please enter your name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                greetinglbl2.Text = gameManager.GetGreeting();
                ShowPanel(GenderPanel);
                GenderPanelFemale.Visible = true;
                GenderPanelMale.Visible = false;
            }
            gender = "female";
        }

        private void MaleBtn_Click(object sender, EventArgs e)
        {
            name = nameTxt.Text;
            NamePanel.Visible = true;
            
            NamePanel.Visible = false;
            if (!gameManager.CreateDetective(name, "Male"))
            {
                MessageBox.Show("Please enter your name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                greetinglbl1.Text = gameManager.GetGreeting();
                ShowPanel(GenderPanel);
                GenderPanelMale.Visible = true;
                GenderPanelFemale.Visible = false;
            }
            gender = "male";
        }

        private void ContinueBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(guidePanel);
        }

        private void ContinueFemaleBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(guidePanel);
        }

        private void vasePic_Click(object sender, EventArgs e)
        {
            vasePic.Visible = false;
            
        }

        private void bloodyglovePic_Click(object sender, EventArgs e)
        {
            bloodyglovePic.Visible = false;
        }

        private void shoeprintPic_Click(object sender, EventArgs e)
        {
            shoeprintPic.Visible = false;
        }

        private void idcardPic_Click(object sender, EventArgs e)
        {
            idcardPic.Visible = false;
        }

        private void carkeysPic_Click(object sender, EventArgs e)
        {
            carkeysPic.Visible = false;
        }

        private void bedroomBtn_Click(object sender, EventArgs e)
        {
            currentRoom = "Bedroom";
            if (!roomPuzzleSolved[currentRoom])
            {
                currentPuzzle = new Bedroom();
                puzzleLbl.Text = currentPuzzle.GetRandomRiddle();
                ShowPanel(puzzlePanel);
            }
            else
            {
                ShowPanel(bedroomPanel);
            }
            
            
        }

        private void KitchenBtn_Click(object sender, EventArgs e)
        {
            currentRoom = "Kitchen";
            if (!roomPuzzleSolved[currentRoom])
            {
                currentPuzzle = new Kitchen();
                puzzleLbl.Text = currentPuzzle.GetRandomRiddle();
                ShowPanel(puzzlePanel);
            }
            else
            {
                ShowPanel(kitchenPanel);
            }
        }

        private void LibraryBtn_Click(object sender, EventArgs e)
        {
            currentRoom = "Library";
            if (!roomPuzzleSolved[currentRoom])
            {
                currentPuzzle = new Library();
                puzzleLbl.Text = currentPuzzle.GetRandomRiddle();
                ShowPanel(puzzlePanel);
            }
            else
            {
                ShowPanel(LibraryPanel);
            }

        }

        private void GardenBtn_Click(object sender, EventArgs e)
        {
            currentRoom = "Garden";
            if (!roomPuzzleSolved[currentRoom])
            {
                currentPuzzle = new Garden();
                puzzleLbl.Text = currentPuzzle.GetRandomRiddle();
                ShowPanel(puzzlePanel);
            }
            else
            {
                ShowPanel(gardenPanel);
            }
        }

        private void inventoryPic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }

        private void OfficeSymbolPic_Click(object sender, EventArgs e)
        {
            Office();
        }

        private void XBtn_Click(object sender, EventArgs e)
        {
            Inventory_Panel.Visible = false;
        }

        private void backbedroomBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(livingRoomPanel);
        }

        private void inventoryroomPic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }
        private void officeroomPic_Click(object sender, EventArgs e)
        {
            Office();
        }

        private void InventorykitchenPic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }

        private void officeKitchenPic_Click(object sender, EventArgs e)
        {
            Office();
        }

        private void backKitchenBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(livingRoomPanel);
        }

        private void inventoryGardenPic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }

        private void backGardenBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(livingRoomPanel);
        }

        private void InvetorylibraryPic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }

        private void BackLibraryBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(livingRoomPanel);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Office();
        }

        private void XpuzzleBtn_Click(object sender, EventArgs e)
        {
            puzzlePanel.Visible = false;
        }

        private void okaypuzBtn_Click(object sender, EventArgs e)
        {

            string answer = answerpuzTxt.Text.Trim();

            if (currentPuzzle.CheckAnswer(answer))
            {
                // Mark the room's puzzle as solved
                roomPuzzleSolved[currentRoom] = true;

                puzzlePanel.Visible = false;

                switch (currentRoom)
                {
                    case "Bedroom":
                        ShowPanel(bedroomPanel);
                        break;
                    case "Kitchen":
                        ShowPanel(kitchenPanel);
                        break;
                    case "Library":
                        ShowPanel(LibraryPanel);
                        break;
                    case "Garden":
                        ShowPanel(gardenPanel);
                        break;
                }
            }
            else if (!currentPuzzle.HasAttemptsLeft())
            {
                MessageBox.Show("Access Denied! ", "You lose ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowPanel(losepanel);
            }
            else
            {
                MessageBox.Show($"Access Denied! Attempts left: {currentPuzzle.AttemptsLeft}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            answerpuzTxt.Clear();
        }
      
        private void InventoryfemOfficePic_Click(object sender, EventArgs e)
        {
            ShowPanel(Inventory_Panel);
        }

        private void officeGardenPic_Click_1(object sender, EventArgs e)
        {
            Office();
        }

        private void officeRoomPic_Click_1(object sender, EventArgs e)
        {
            Office();
        }

        private void backOfficeBtn_Click(object sender, EventArgs e)
        {
            if (previousPanel != null)
            {
                ShowPanel(previousPanel);
            }
            else
            {
                ShowPanel(livingRoomPanel); 
            }
        }

        private void interogateBtn_Click(object sender, EventArgs e)
        {
            var uncollectedEvidence = evidenceItems.Where(ev => !ev.IsCollected).ToList();

            if (!uncollectedEvidence.Any())
            {
                MessageBox.Show("You have collected all evidence.");
                ShowPanel(loungePanel);
            }
            else
            {
                var evidenceByRoom = uncollectedEvidence
                     .GroupBy(ev => ev.Room)
                     .ToDictionary(group => group.Key, group => group.Select(ev => ev.Name).ToList());

                StringBuilder messageBuilder = new StringBuilder("You haven't collected all evidence.\nMissing items:");

                foreach (var room in evidenceByRoom)
                {
                    messageBuilder.AppendLine($"\nRoom: {room.Key}");
                    foreach (var item in room.Value)
                    {
                        messageBuilder.AppendLine($"- {item}");
                    }
                }

                MessageBox.Show(messageBuilder.ToString(), "Missing Evidence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            

        }

        private void lockerLibPic_Click(object sender, EventArgs e)
        {
            ShowPanel(codepanel);
        }

        private void crossCodeBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(LibraryPanel);
        }

        private void okayCodeBtn_Click(object sender, EventArgs e)
        {
            string answer = codeTxt.Text.Trim();
            if (answer=="98665")
            {
                ShowPanel(knifePanel);

                
            }
            else
            {
                ShowPanel(losepanel);
            }
        }

        private void ContinueLoungeBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(officePanel);
        }

        private void backLoungeBtn_Click(object sender, EventArgs e)
        {
            Office();
        }

        private void wifePic_Click(object sender, EventArgs e)
        {
            ShowPanel(interogatePanel);
            HideConvoPictures();
            if (gender == "male")
            {
                male_wifePic.Visible = true;
            }
            else 
            {
                female_wifePic.Visible = true;
            }
        }

        private void FrendPic_Click(object sender, EventArgs e)
        {
            ShowPanel(interogatePanel);
            HideConvoPictures();
            if (gender == "male")
            {
                male_friendPic.Visible = true;
            }
            else
            {
                female_friendPic.Visible = true;
            }
        }

        private void maidPic_Click(object sender, EventArgs e)
        {
            ShowPanel(interogatePanel);
            HideConvoPictures();
            if (gender == "male")
            {
                male_maidPic.Visible = true;
            }
            else
            {
                female_maidPic.Visible = true;
            }
        }

        private void ManagerPic_Click(object sender, EventArgs e)
        {
            ShowPanel(interogatePanel);
            HideConvoPictures();
            if (gender == "male")
            {
                male_managerPic.Visible = true;
            }
            else
            {
                female_managerPic.Visible = true;
            }
        }

        private void CrossinterogateBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(loungePanel);
        }

        private void officePic_Click(object sender, EventArgs e)
        {

        }

        private void wifeOfficePic_Click(object sender, EventArgs e)
        {
            ShowPanel(winPanel);
        }

        private void managerofficePic_Click(object sender, EventArgs e)
        {
            ShowPanel(losepanel);
        }

        private void maidofficePic_Click(object sender, EventArgs e)
        {
            ShowPanel(losepanel);
        }

        private void friendofficePic_Click(object sender, EventArgs e)
        {
            ShowPanel(losepanel);
        }

        private void backFOfficeBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(loungePanel);
        }

        private void ContinueGuidaBtn_Click(object sender, EventArgs e)
        {
            ShowPanel(livingRoomPanel);
        }

        private void replaywinBtn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void replayLooseBtn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void bloodyKnifePic_Click(object sender, EventArgs e)
        {
            knifePanel.Visible = false;
            codepanel.Visible = false;
        }
    }
}

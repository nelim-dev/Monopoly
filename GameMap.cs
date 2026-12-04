using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Monopoly
{
    public partial class GameMap : Form
    {
        private Start StartF = null;
        private int PlayersCount = 0;
        private Game FGame = null;
        private PictureBox[] PlayerPBox = new PictureBox[4];//массив picturebox с изображениями игроков
        private Panel[] Panels = new Panel[40];//массив с панелями
        private RadioButton[] CellRadioButtons = new RadioButton[40];
        private RadioButton[] PlayerRadioButtons = new RadioButton[4];
        private int selectedcellInRadioButton = 1;
        private int selectedPlayerInRadiobutton = 1;
        private Image Cube1 = Properties.Resources.CUBE1 as Bitmap;// изображениe с числом кубика 1
        private Image Cube2 = Properties.Resources.CUBE2 as Bitmap;// изображениe с числом кубика 2
        private Image Cube3 = Properties.Resources.CUBE3 as Bitmap;// изображениe с числом кубика 3
        private Image Cube4 = Properties.Resources.CUBE4 as Bitmap;// изображениe с числом кубика 4
        private Image Cube5 = Properties.Resources.CUBE5 as Bitmap;// изображениe с числом кубика 5
        private Image Cube6 = Properties.Resources.CUBE6 as Bitmap;// изображениe с числом кубика 6
        private PictureBox[,] PictureHouses = new PictureBox[40,5];
        private PictureBox[] TopPanelPictureBoxes = new PictureBox[40];
        private ListBox[] DepositeListBoxes =  new ListBox[4];
        private TextBox[] FullActivePriceTextBoxes = new TextBox[4];
        public GameMap()
        {
            InitializeComponent();
        }
        public GameMap(Start f)
        {
            StartF = f;
            InitializeComponent();
            StartF.Hide();
            {//заполнение массива PlayerBox
                PlayerPBox[0] = Player1Picture;
                PlayerPBox[1] = Player2Picture;
                PlayerPBox[2] = Player3Picture;
                PlayerPBox[3] = Player4Picture;
            }
            {//заполнение массива Panels (присваиваются существующие панели согласно номерам, для дальнейшей работы с ними)
                Panels[0] = panel1;
                Panels[1] = panel2;
                Panels[2] = panel3;
                Panels[3] = panel4;
                Panels[4] = panel5;
                Panels[5] = panel6;
                Panels[6] = panel7;
                Panels[7] = panel8;
                Panels[8] = panel9;
                Panels[9] = panel10;
                Panels[10] = panel11;
                Panels[11] = panel12;
                Panels[12] = panel13;
                Panels[13] = panel14;
                Panels[14] = panel15;
                Panels[15] = panel16;
                Panels[16] = panel17;
                Panels[17] = panel18;
                Panels[18] = panel19;
                Panels[19] = panel20;
                Panels[20] = panel21;
                Panels[21] = panel22;
                Panels[22] = panel23;
                Panels[23] = panel24;
                Panels[24] = panel25;
                Panels[25] = panel26;
                Panels[26] = panel27;
                Panels[27] = panel28;
                Panels[28] = panel29;
                Panels[29] = panel30;
                Panels[30] = panel31;
                Panels[31] = panel32;
                Panels[32] = panel33;
                Panels[33] = panel34;
                Panels[34] = panel35;
                Panels[35] = panel36;
                Panels[36] = panel37;
                Panels[37] = panel38;
                Panels[38] = panel39;
                Panels[39] = panel40;
            }
            {//массив радиокнопок выбора игрока
                PlayerRadioButtons[0] = PradioButton1;
                PlayerRadioButtons[1] = PradioButton2;
                PlayerRadioButtons[2] = PradioButton3;
                PlayerRadioButtons[3] = PradioButton4;
            }
            {//массив радиокнопок выбора ячейки
                CellRadioButtons[0] = radioButton2;
                CellRadioButtons[1] = radioButton3;
                CellRadioButtons[2] = radioButton4;
                CellRadioButtons[3] = radioButton5;
                CellRadioButtons[4] = radioButton6;
                CellRadioButtons[5] = radioButton7;
                CellRadioButtons[6] = radioButton8;
                CellRadioButtons[7] = radioButton9;
                CellRadioButtons[8] = radioButton10;
                CellRadioButtons[9] = radioButton11;
                CellRadioButtons[10] = radioButton12;
                CellRadioButtons[11] = radioButton13;
                CellRadioButtons[12] = radioButton14;
                CellRadioButtons[13] = radioButton15;
                CellRadioButtons[14] = radioButton16;
                CellRadioButtons[15] = radioButton17;
                CellRadioButtons[16] = radioButton18;
                CellRadioButtons[17] = radioButton19;
                CellRadioButtons[18] = radioButton20;
                CellRadioButtons[19] = radioButton21;
                CellRadioButtons[20] = radioButton22;
                CellRadioButtons[21] = radioButton23;
                CellRadioButtons[22] = radioButton24;
                CellRadioButtons[23] = radioButton25;
                CellRadioButtons[24] = radioButton26;
                CellRadioButtons[25] = radioButton27;
                CellRadioButtons[26] = radioButton28;
                CellRadioButtons[27] = radioButton29;
                CellRadioButtons[28] = radioButton30;
                CellRadioButtons[29] = radioButton31;
                CellRadioButtons[30] = radioButton32;
                CellRadioButtons[31] = radioButton33;
                CellRadioButtons[32] = radioButton34;
                CellRadioButtons[33] = radioButton35;
                CellRadioButtons[34] = radioButton36;
                CellRadioButtons[35] = radioButton37;
                CellRadioButtons[36] = radioButton38;
                CellRadioButtons[37] = radioButton39;
                CellRadioButtons[38] = radioButton40;
                CellRadioButtons[39] = radioButton41;

            }
            {
                TopPanelPictureBoxes[1] = pictureBox2;
                TopPanelPictureBoxes[3] = pictureBox4;
                TopPanelPictureBoxes[6] = pictureBox7;
                TopPanelPictureBoxes[8] = pictureBox9;
                TopPanelPictureBoxes[9] = pictureBox10;
                TopPanelPictureBoxes[11] = pictureBox12;
                TopPanelPictureBoxes[13] = pictureBox14;
                TopPanelPictureBoxes[13] = pictureBox15;
                TopPanelPictureBoxes[16] = pictureBox17;
                TopPanelPictureBoxes[18] = pictureBox19;
                TopPanelPictureBoxes[19] = pictureBox20;
                TopPanelPictureBoxes[21] = pictureBox22;
                TopPanelPictureBoxes[23] = pictureBox24;
                TopPanelPictureBoxes[24] = pictureBox25;
                TopPanelPictureBoxes[26] = pictureBox27;
                TopPanelPictureBoxes[27] = pictureBox28;
                TopPanelPictureBoxes[29] = pictureBox30;
                TopPanelPictureBoxes[31] = pictureBox32;
                TopPanelPictureBoxes[32] = pictureBox33;
                TopPanelPictureBoxes[34] = pictureBox35;
                TopPanelPictureBoxes[37] = pictureBox38;
                TopPanelPictureBoxes[39] = pictureBox40;
            }
            {
                DepositeListBoxes[0] = P1DepositeListBox;
                DepositeListBoxes[1] = P2DepositeListBox;
                DepositeListBoxes[2] = P3DepositeListBox;
                DepositeListBoxes[3] = P4DepositeListBox;
            }
            {
                FullActivePriceTextBoxes[0] = P1FullActivePriceTextBox;
                FullActivePriceTextBoxes[1] = P2FullActivePriceTextBox;
                FullActivePriceTextBoxes[2] = P3FullActivePriceTextBox;
                FullActivePriceTextBoxes[3] = P4FullActivePriceTextBox;
            }
            FGame = new Game(this, StartF.getCheckedRadiobuttonNumber());//создание объекта класса руководящего игрой и управляющего её элементами
            if (StartF.getCheckedRadiobuttonNumber() == 2)//узнаём количесство играющих игроков
            {
                PlayersCount = 2;
            }
            else
            {
                if(StartF.getCheckedRadiobuttonNumber() == 3)
                {
                    PlayersCount = 3;
                }
                else
                {
                    PlayersCount= 4;
                }
            }

            if(PlayersCount == 2)//скрываем лишние элементы лишних 2-ух игроков
            {
                HidePlayerElements(3);
                HidePlayerElements(4);

            }
            if(PlayersCount == 3)//скрываем элементы лишнего игрока
            {
                HidePlayerElements(4);
            }
        }

        public void HideBankruptPlayerElements(int PlayerNumber)
        {
            HidePlayerElements(PlayerNumber);
            if(PlayerNumber == 1)
            {
                P1Text.Show();
                P1Picture.Show();
                P1Text.Text = "Player 1 Банкрот!";
            }
            if (PlayerNumber == 2)
            {
                P2Text.Show();
                P2Picture.Show();
                P2Text.Text = "Player 2 Банкрот!";
            }
            if (PlayerNumber == 3)
            {
                P3Text.Show();
                P3Picture.Show();
                P3Text.Text = "Player 3 Банкрот!";
            }
            if (PlayerNumber == 4)
            {
                P4Text.Show();
                P4Picture.Show();
                P4Text.Text = "Player 4 Банкрот!";
            }
        }
        public void HidePlayerElements(int PlayerNumber)
        {
            if (PlayerNumber == 1)
            {
                Player1Picture.Hide();
                P1Text.Hide();
                P1Picture.Hide();
                P1MoneyTextBox.Hide();
                PradioButton1.Hide();
                label82.Hide();
                P1DepositeListBox.Hide();
                P1DepositeText.Hide();
                PlayerMoneyLabel1.Hide();
                P1FullActivePriceTextBox.Hide();
                P1FullActivePriceLabel.Hide();
            }
            if (PlayerNumber == 2)
            {
                Player2Picture.Hide();
                P2Text.Hide();
                P2Picture.Hide();
                P2MoneyTextBox.Hide();
                PradioButton2.Hide();
                label84.Hide();
                P2DepositeListBox.Hide();
                P2DepositeText.Hide();
                PlayerMoneyLabel2.Hide();
                P2FullActivePriceTextBox.Hide();
                P2FullActivePriceLabel.Hide();
            }
            if (PlayerNumber == 3)
            {
                Player3Picture.Hide();
                P3Text.Hide();
                P3Picture.Hide();
                P3MoneyTextBox.Hide();
                PradioButton3.Hide();
                label86.Hide();
                P3DepositeListBox.Hide();
                P3DepositeText.Hide();
                PlayerMoneyLabel3.Hide();
                P3FullActivePriceTextBox.Hide();
                P3FullActivePriceLabel.Hide();
            }
            if (PlayerNumber == 4)
            {
                Player4Picture.Hide();
                P4Text.Hide();
                P4Picture.Hide();
                P4MoneyTextBox.Hide();
                PradioButton4.Hide();
                label87.Hide();
                P4DepositeListBox.Hide();
                P4DepositeText.Hide();
                PlayerMoneyLabel4.Hide();
                P4FullActivePriceTextBox.Hide();
                P4FullActivePriceLabel.Hide();
            }
        }

        private void GameMap_FormClosed(object sender, FormClosedEventArgs e)
        {
            StartF.Show();
        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.RotateTransform(90);
        }

        private void label1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);
            e.Graphics.RotateTransform(-90);
            SizeF textSize = e.Graphics.MeasureString(label1.Text, label1.Font);
            label1.Width = (int)textSize.Height + 2;
            label1.Height = (int)textSize.Width + 2;
            e.Graphics.TranslateTransform(-label1.Height / 2, label1.Width / 2);
            e.Graphics.DrawString(label1.Text, label1.Font, Brushes.Black, -(textSize.Width / 2), -(textSize.Height / 2));
        }

        private void label1_Paint_1(object sender, PaintEventArgs e)
        {
            e.Graphics.RotateTransform(30);
            e.Graphics.DrawString(Text, Font, Brushes.Black, 0, 0);
        }

        private void button1_Click(object sender, EventArgs e)//вызываем метод класса Game обновляющий игру, оновляем ячейки с деньгами игроков 
        {
            FGame.Update();
        }

        public void UpdateTextPlayersMoney()
        {
            P1MoneyTextBox.Text = FGame.GetPlayerMoney(1).ToString();
            P2MoneyTextBox.Text = FGame.GetPlayerMoney(2).ToString();
            if (PlayersCount > 2)
            {
                P3MoneyTextBox.Text = FGame.GetPlayerMoney(3).ToString();
                if (PlayersCount > 3)
                {
                    P4MoneyTextBox.Text = FGame.GetPlayerMoney(4).ToString();
                }
            }
        }
        public void PlayerLocationUpdate(int PlayerNumber, int X, int Y)//обновляем положение фигурки игрока
        {
            if (PlayerNumber > 0 && PlayerNumber < 5)
            {

                PlayerPBox[PlayerNumber - 1].Location = new Point(X, Y);
                PlayerPBox[PlayerNumber - 1].BringToFront();
            }
        }

        public void DicePictureUpdate(int DiceNumber1, int DiceNumber2)//вывод нужной картинки кубика соотв. выпавшему числу
        {
            switch (DiceNumber1)
            {
                case 1:
                    DicePicture1.Image = Cube1;
                    break;
                case 2:
                    DicePicture1.Image = Cube2;
                    break;
                case 3:
                    DicePicture1.Image = Cube3;
                    break;
                case 4:
                    DicePicture1.Image = Cube4;
                    break;
                case 5:
                    DicePicture1.Image = Cube5;
                    break;
                case 6:
                    DicePicture1.Image = Cube6;
                    break;
            }
            switch (DiceNumber2)
            {
                case 1:
                    DicePicture2.Image = Cube1;
                    break;
                case 2:
                    DicePicture2.Image = Cube2;
                    break;
                case 3:
                    DicePicture2.Image = Cube3;
                    break;
                case 4:
                    DicePicture2.Image = Cube4;
                    break;
                case 5:
                    DicePicture2.Image = Cube5;
                    break;
                case 6:
                    DicePicture2.Image = Cube6;
                    break;
            }
        }

        public int getPanelX(int panelNumber)
        {
            int panelX = Panels[panelNumber-1].Location.X;
            return panelX;
        }

        public int getPanelY(int panelNumber)
        {
            int panelY = Panels[panelNumber-1].Location.Y;
            return panelY;
        }

        public int getPanelWidth(int panelNumber)
        {
            int panelWidth = Panels[panelNumber-1].Width;
            return panelWidth;
        }

        public int getPanelHeight(int panelNumber)
        {
            int panelWidth = Panels[panelNumber - 1].Height;
            return panelWidth;
        }

        public Color getPanelBackColor(int panelNumber)
        {
            return Panels[panelNumber - 1].BackColor;
        }

        public void SetPanelBackColor(int panelNumber, Color NewColor)
        {
            Panels[panelNumber-1].BackColor = NewColor;
        }

        public void SetPlayerBackColor(int PlayerNumber, Color NewColor)
        {
            PlayerPBox[PlayerNumber-1].BackColor = NewColor;
        }

        public void UpdateFullActivePrice(int PlayerNumber, int FullCellsPrice)
        {
            FullActivePriceTextBoxes[PlayerNumber-1].Text = FullCellsPrice.ToString();
        }

        public void SwitchBuyButton(bool S)//перключение возможности нажатия кнопки покупки ничейной ячейки
        {
            if(S == true)
            {
               BuyButton.Enabled = true;
            }
            else
            {
                BuyButton.Enabled = false;
            }

        }

        public void SwitchHouseBuildButton(bool S)
        {
            if (S == true)
            {
                HouseBuildButton.Enabled = true;
            }
            else
            {
                HouseBuildButton.Enabled = false;
            }
        }

        public void SwitchHouseDownButton(bool S)
        {
            if (S == true)
            {
                HouseDownButton.Enabled = true;
            }
            else
            {
                HouseDownButton.Enabled = false;
            }
        }

        public void SwitchSellCellToPlayerButton(bool S)
        {
            if(S == true)
            {
                SellToPlayerButton.Enabled = true;
            }
            else
            {
                SellToPlayerButton.Enabled = false;
            }
        }

        public void SwitchDepositeCellButton(bool S)
        {
         if(S == true)
            {
                DepositeCell.Enabled= true;
            }
            else
            {
                DepositeCell.Enabled = false;
            }
        }

        public void SwitchUnDepositeCellButton(bool S)
        {
            if (S == true)
            {
                UnDepositeCell.Enabled = true;
            }
            else
            {
                UnDepositeCell.Enabled = false;
            }
        }

        public void SwitchNextStepButton(bool S)
        {
            if(S == true)
            {
                NextStepButton.Enabled = true;
            }
            else
            {
                NextStepButton.Enabled = false;
            }
        }
        public int getCheckedCellRadioButton()
        {
            int NumberOfCheckedButton = 0;

            return NumberOfCheckedButton;
        }

        public int getSellToPlayerCellCost()
        {
            if (SellToPlayerCellCost.Text != "")
            {
                return Convert.ToInt32(SellToPlayerCellCost.Text);
            }
            else
            {
                return 0;
            }
        }

        private void button2_Click(object sender, EventArgs e)//покупка ничейной ячейки игроком по нажатию на кнопку
        {
            FGame.BuyCell();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < CellRadioButtons.Length; i++ ){
                if (CellRadioButtons[i].Checked == true) {
                    selectedcellInRadioButton = i+1;
                    groupBox1.Text = "Выбранная ячейка: " + selectedcellInRadioButton.ToString();
                }
            }
            FGame.SwitchHouseBuildButton();
            FGame.SwithHouseDownButton();
            FGame.SwitchSellCellToPlayerButton();
            FGame.SwithDepositeCellButton();
            FGame.SwithUnDepositeCellButton();
        }

        private void PradioButton1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < PlayerRadioButtons.Length; i++)
            {
                if (PlayerRadioButtons[i].Checked == true)
                {
                    selectedPlayerInRadiobutton = i + 1;
                    groupBox2.Text = "Выбранный игрок: " + selectedPlayerInRadiobutton.ToString();
                }
            }
            FGame.SwitchSellCellToPlayerButton();
        }

        public void BuildHouses(int CellNumber, int HouseLevel, int X, int Y)
        {
            if (HouseLevel <= 5)
            {

                    if (CellNumber < 11)
                    {
                    if (HouseLevel == 1)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel-1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 2)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel-1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X+15, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 3)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 30, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 4)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 45, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 5)
                    {
                        PictureHouses[CellNumber - 1, 0].Visible = false;
                        PictureHouses[CellNumber - 1, 1].Visible = false;
                        PictureHouses[CellNumber - 1, 2].Visible = false;
                        PictureHouses[CellNumber - 1, 3].Visible = false;
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = RedHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = RedHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = RedHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X+70/2-30/2, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                }
                    if (CellNumber > 11 && CellNumber < 21) {
                    if (HouseLevel == 1)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X+110, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 2)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 125, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 3)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 110, Y+30);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 4)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 125, Y+30);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 5)
                    {
                        PictureHouses[CellNumber - 1, 0].Visible = false;
                        PictureHouses[CellNumber - 1, 1].Visible = false;
                        PictureHouses[CellNumber - 1, 2].Visible = false;
                        PictureHouses[CellNumber - 1, 3].Visible = false;
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = RedHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = RedHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = RedHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 110 , Y + 70/2 - 35/2);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                }
                    if (CellNumber > 21 && CellNumber < 31) {
                    if (HouseLevel == 1)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X, Y + 110);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 2)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 15, Y + 110);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 3)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 30, Y + 110);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 4)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 45, Y + 110);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 5)
                    {
                        PictureHouses[CellNumber - 1, 0].Visible = false;
                        PictureHouses[CellNumber - 1, 1].Visible = false;
                        PictureHouses[CellNumber - 1, 2].Visible = false;
                        PictureHouses[CellNumber - 1, 3].Visible = false;
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = RedHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = RedHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = RedHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 70 / 2 - 30 / 2, Y + 110);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                }
                    if (CellNumber > 31 && CellNumber <= 40)
                    {
                    if (HouseLevel == 1)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 2)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 15, Y);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 3)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X, Y + 30);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 4)
                    {
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = GreenHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = GreenHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = GreenHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X + 15, Y + 30);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                    if (HouseLevel == 5)
                    {
                        PictureHouses[CellNumber - 1, 0].Visible = false;
                        PictureHouses[CellNumber - 1, 1].Visible = false;
                        PictureHouses[CellNumber - 1, 2].Visible = false;
                        PictureHouses[CellNumber - 1, 3].Visible = false;
                        PictureHouses[CellNumber - 1, HouseLevel - 1] = new PictureBox();
                        panel41.Controls.Add(PictureHouses[CellNumber - 1, HouseLevel - 1]);//добавляет элемент на панель с игровой доской, а не на основную форму(например чтобы правильно считались координаты учитывая расположение панели и т.д.)
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Size = RedHouse.Size;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].SizeMode = RedHouse.SizeMode;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BackColor = TopPanelPictureBoxes[CellNumber - 1].BackColor;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Image = RedHouse.Image;
                        PictureHouses[CellNumber - 1, HouseLevel - 1].Location = new Point(X, Y + 70/2 - 35/2);
                        PictureHouses[CellNumber - 1, HouseLevel - 1].BringToFront();
                    }
                }


            }
        }

        public void setChanceLabelText(string S)
        {
            ChanceLabel.Text = S;
        }

        public void DownHouses(int CellNumber, int HouseLevel)
        {
            if(HouseLevel == 5)
            {
                PictureHouses[CellNumber - 1, 0].Visible = true;
                PictureHouses[CellNumber - 1, 1].Visible = true;
                PictureHouses[CellNumber - 1, 2].Visible = true;
                PictureHouses[CellNumber - 1, 3].Visible = true;
            }
            PictureHouses[CellNumber - 1, HouseLevel - 1].Dispose();

        }
        public int getSelectedCellInRadioButton()
        {
            return selectedcellInRadioButton;
        }

        public int getSelectedPlayerInRadiobutton()
        {
            return selectedPlayerInRadiobutton;
        }

        private void HouseBuildButton_Click(object sender, EventArgs e)
        {
            FGame.UpHouse(selectedcellInRadioButton);
        }

        private void HouseSellButton_Click(object sender, EventArgs e)
        {
            FGame.DownHouse(selectedcellInRadioButton);
        }

        private void SellToPlayerButton_Click(object sender, EventArgs e)
        {
            FGame.SellCellToPlayer();
        }

        public bool getPlayerPermission()
        {
            DialogResult result = MessageBox.Show(
            "Покупатель согласен купить клетку ?",
            "Сообщение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1,
            MessageBoxOptions.DefaultDesktopOnly);

            if (result == DialogResult.Yes)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8) // цифры и клавиша BackSpace
            {
                e.Handled = true;
            }

        }

        private void SellToPlayerCellCost_TextChanged(object sender, EventArgs e)
        {
            FGame.SwitchSellCellToPlayerButton();
        }

        private void DepositeCell_Click(object sender, EventArgs e)
        {
            FGame.DepositeCell();
        }

        private void UnDepositeCell_Click(object sender, EventArgs e)
        {
            FGame.UnDepositeCell();
        }

        public void AddDepositeCellNumberToListBox(int PlayerNumber, int CellNumber)
        {
            DepositeListBoxes[PlayerNumber-1].Items.Add(CellNumber.ToString());
        }

        public void RemoveDepositeCellNumberFromListBox(int PlayerNumber, int CellNumber)
        {
            DepositeListBoxes[PlayerNumber - 1].Items.Remove(CellNumber.ToString());
        }

        public void WinnerShowBox(int PlayerNumber)
        {
            MessageBox.Show(
            ("Игрок: "+ PlayerNumber.ToString() + " Победил!!!!"),
            "Сообщение",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1,
            MessageBoxOptions.DefaultDesktopOnly);
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}

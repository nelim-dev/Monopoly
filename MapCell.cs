using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monopoly
{
    internal class MapCell
    {
        private int CellNumber;
        private int X;
        private int Y;
        private int Width;
        private int Height;
        private int Owner = 0;
        private Color CellBackColor;
        private GameMap GMap;
        private int Cost;
        private int RentalPrice1;
        private int RentalPrice2;
        private int RentalPrice3;
        private int RentalPrice4;
        private int RentalPrice5;
        private int RentalPrice6;
        private bool Upgradeble = false;
        private int HouseLevel = 0;
        private bool Deposite = false;
        public MapCell(int Number, GameMap GM, int C,int RPrice1,int RPrice2,int RPrice3, int RPrice4,int RPrice5, int RPrice6)
        {
            RentalPrice1 = RPrice1;
            RentalPrice2 = RPrice2;
            RentalPrice3 = RPrice3;
            RentalPrice4 = RPrice4;
            RentalPrice5 = RPrice5;
            RentalPrice6 = RPrice6;
            Cost = C;
            GMap = GM;
            CellNumber = Number;
            X = GMap.getPanelX(CellNumber);
            Y = GMap.getPanelY(CellNumber);
            Width = GMap.getPanelWidth(CellNumber);
            Height = GMap.getPanelHeight(CellNumber);
            CellBackColor = GMap.getPanelBackColor(CellNumber);
            if(CellNumber == 1 || CellNumber == 3 || CellNumber == 5 || CellNumber == 8 || CellNumber == 11 || CellNumber == 18 || CellNumber == 21 || CellNumber == 23 || CellNumber == 31 || CellNumber == 34 || CellNumber == 37 || CellNumber == 39)
            {
                Owner = 5;//нейтральные клетки, которые нельзя купить
            }
        }

        public int getRentalPrice()
        {
            if (Deposite == true)
            {
                return 0;
            }
            else
            {
                switch (HouseLevel)
                {
                    case 0: return RentalPrice1; break;
                    case 1: return RentalPrice2; break;
                    case 2: return RentalPrice3; break;
                    case 3: return RentalPrice4; break;
                    case 4: return RentalPrice5; break;
                    case 5: return RentalPrice6; break;
                    default: return RentalPrice1; break;
                }
            }
        }

        public void setDepositeCell(bool S)
        {
            Deposite = S;
        }

        public bool getDepositeCell()
        {
            return Deposite;
        }
        public void UpHouseLevel()
        {
            if( HouseLevel < 5)
            {
                HouseLevel = HouseLevel + 1;
            }

        }
        
        public void DownHouseLevel()
        {
            if( HouseLevel > 0) {
            HouseLevel = HouseLevel - 1;
            }
        }
        public int GetHouseLevel()
        {
            return HouseLevel;

        }

        public int GetCellNumber()
        {
            return CellNumber;
        }

        public int getX()
        {
            return X;
        }
        public int getY()
        {
            return Y;
        }
        public int getWidth()
        {
            return Width;
        }
        public int getHeight()
        {
            return Height;
        }

        public void SetCellBackColor(Color NewColor) {
            GMap.SetPanelBackColor(CellNumber, NewColor);
            CellBackColor = NewColor;
        }
        public Color GetBackColor()
        {
            return CellBackColor;
        }

        public int GetOwner()
        {
            return Owner;
        }

        public void SetOwner(int NewOwner,Color NewColor)
        {
            Owner = NewOwner;
            CellBackColor = NewColor;
        }
        public int getCost()
        {
            return Cost;
        }

        public bool getUpgradeble()
        {
            return Upgradeble;
        }
        public void setUpgradeble (bool S)
        {
            if(S == true)
            {
                Upgradeble = true;
            }
            else
            {
                Upgradeble= false;
            }
        }

        public void setRentalPrice(int Price)
        {
            RentalPrice1 = Price;
        }
    }
}

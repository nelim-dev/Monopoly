using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monopoly
{
    internal class MapLogic
    {
        MapCell[] cells = new MapCell[40];
        private GameMap GMap;
        public MapLogic(GameMap GM) {
            GMap = GM;
            for (int i = 0; i < 40; i++ )
            {
                cells[i] = CreateCell(i, GMap);
            }
        }

        private MapCell CreateCell(int i, GameMap GM)
        {
            int RentalPrice1;//арендная плата без домиков(или стандартная для ЖД и Водопровода с Электричеством)
            int RentalPrice2;//аренддная плата с 1 домом
            int RentalPrice3;//арендная плата с 2 домами
            int RentalPrice4;//арендная плата с 3 домамми
            int RentalPrice5;//аренданя плата с 4 домами
            int RentalPrice6;//арендная плата с отелем
            switch (i) {
                case 1: RentalPrice1 = 2; break;//Житная
                case 3: RentalPrice1 = 4; break;//Нагатинская
                case 5: RentalPrice1 = 25; break;//рижская ЖД
                case 6: RentalPrice1 = 6; break;//Варшавское Шоссе
                case 8: RentalPrice1 = 6; break;// Ул Огарева
                case 9: RentalPrice1 = 8; break;//Первая Парковая
                case 11: RentalPrice1 = 10; break;//Ул Полянка
                case 12: RentalPrice1 = 25; break;//Электростанция
                case 13: RentalPrice1 = 10; break;//Ул Сретенка
                case 14: RentalPrice1 = 12; break;//Ул Полянка
                case 15: RentalPrice1 = 25; break;//Курская ЖД
                case 16: RentalPrice1 = 14; break;//Рязанский проспект
                case 18: RentalPrice1 = 14; break;//Вавилова
                case 19: RentalPrice1 = 16; break;//Рублевское Шоссе
                case 21: RentalPrice1 = 18; break;//Тверская
                case 23: RentalPrice1 = 18; break;//Пушкинская
                case 24: RentalPrice1 = 20; break;//Площадь Маяковского
                case 25: RentalPrice1 = 25; break;//Казанская ЖД
                case 26: RentalPrice1 = 22; break;//Грузинский Валл
                case 27: RentalPrice1 = 22; break;//Чайковского
                case 28: RentalPrice1 = 25; break;//Водопровод
                case 29: RentalPrice1 = 24; break;//Смоленская
                case 31: RentalPrice1 = 26; break;//Щусева
                case 32: RentalPrice1 = 26; break;//Гоголевский Бульвар
                case 34: RentalPrice1 = 28; break;//Кутузовский проспект
                case 35: RentalPrice1 = 25; break;//Ленинградская ЖД
                case 37: RentalPrice1 = 35; break;//Малая бронная
                case 39: RentalPrice1 = 50; break;//Арбат
                default: RentalPrice1= 0; break;//остальные ячейки
            }
            switch (i)
            {
                case 1: RentalPrice2 = 10; break;
                case 3: RentalPrice2 = 20; break;
                case 6: RentalPrice2 = 30; break;
                case 8: RentalPrice2 = 30; break;
                case 9: RentalPrice2 = 40; break;
                case 11: RentalPrice2 = 50; break;
                case 13: RentalPrice2 = 50; break;
                case 14: RentalPrice2 = 60; break;
                case 16: RentalPrice2 = 70; break;
                case 18: RentalPrice2 = 70; break;
                case 19: RentalPrice2 = 80; break;
                case 21: RentalPrice2 = 90; break;
                case 23: RentalPrice2 = 90; break;
                case 24: RentalPrice2 = 100; break;
                case 26: RentalPrice2 = 110; break;
                case 27: RentalPrice2 = 110; break;
                case 29: RentalPrice2 = 120; break;
                case 31: RentalPrice2 = 130; break;
                case 32: RentalPrice2 = 130; break;
                case 34: RentalPrice2 = 150; break;
                case 37: RentalPrice2 = 175; break;
                case 39: RentalPrice2 = 200; break;
                default: RentalPrice2 = 0; break;
            }
            switch (i)
            {
                case 1: RentalPrice3 = 30; break;
                case 3: RentalPrice3 = 60; break;
                case 6: RentalPrice3 = 90; break;
                case 8: RentalPrice3 = 90; break;
                case 9: RentalPrice3 = 100; break;
                case 11: RentalPrice3 = 150; break;
                case 13: RentalPrice3 = 150; break;
                case 14: RentalPrice3 = 180; break;
                case 16: RentalPrice3 = 200; break;
                case 18: RentalPrice3 = 200; break;
                case 19: RentalPrice3 = 220; break;
                case 21: RentalPrice3 = 250; break;
                case 23: RentalPrice3 = 250; break;
                case 24: RentalPrice3 = 300; break;
                case 26: RentalPrice3 = 330; break;
                case 27: RentalPrice3 = 330; break;
                case 29: RentalPrice3 = 360; break;
                case 31: RentalPrice3 = 390; break;
                case 32: RentalPrice3 = 390; break;
                case 34: RentalPrice3 = 450; break;
                case 37: RentalPrice3 = 500; break;
                case 39: RentalPrice3 = 600; break;
                default: RentalPrice3 = 0; break;
            }
            switch (i)
            {
                case 1: RentalPrice4 = 90; break;
                case 3: RentalPrice4 = 180; break;
                case 6: RentalPrice4 = 270; break;
                case 8: RentalPrice4 = 270; break;
                case 9: RentalPrice4 = 300; break;
                case 11: RentalPrice4 = 450; break;
                case 13: RentalPrice4 = 450; break;
                case 14: RentalPrice4 = 500; break;
                case 16: RentalPrice4 = 550; break;
                case 18: RentalPrice4 = 550; break;
                case 19: RentalPrice4 = 600; break;
                case 21: RentalPrice4 = 700; break;
                case 23: RentalPrice4 = 700; break;
                case 24: RentalPrice4 = 750; break;
                case 26: RentalPrice4 = 800; break;
                case 27: RentalPrice4 = 800; break;
                case 29: RentalPrice4 = 850; break;
                case 31: RentalPrice4 = 900; break;
                case 32: RentalPrice4 = 900; break;
                case 34: RentalPrice4 = 1000; break;
                case 37: RentalPrice4 = 1100; break;
                case 39: RentalPrice4 = 1400; break;
                default: RentalPrice4 = 0; break;
            }
            switch (i)
            {
                case 1: RentalPrice5 = 160; break;
                case 3: RentalPrice5 = 320; break;
                case 6: RentalPrice5 = 400; break;
                case 8: RentalPrice5 = 400; break;
                case 9: RentalPrice5 = 450; break;
                case 11: RentalPrice5 = 625; break;
                case 13: RentalPrice5 = 625; break;
                case 14: RentalPrice5 = 700; break;
                case 16: RentalPrice5 = 750; break;
                case 18: RentalPrice5 = 750; break;
                case 19: RentalPrice5 = 800; break;
                case 21: RentalPrice5 = 875; break;
                case 23: RentalPrice5 = 875; break;
                case 24: RentalPrice5 = 925; break;
                case 26: RentalPrice5 = 975; break;
                case 27: RentalPrice5 = 975; break;
                case 29: RentalPrice5 = 1025; break;
                case 31: RentalPrice5 = 1100; break;
                case 32: RentalPrice5 = 1100; break;
                case 34: RentalPrice5 = 1200; break;
                case 37: RentalPrice5 = 1300; break;
                case 39: RentalPrice5 = 1700; break;
                default: RentalPrice5 = 0; break;
            }
            switch (i)
            {
                case 1: RentalPrice6 = 250; break;
                case 3: RentalPrice6 = 450; break;
                case 6: RentalPrice6 = 550; break;
                case 8: RentalPrice6 = 550; break;
                case 9: RentalPrice6 = 600; break;
                case 11: RentalPrice6 = 750; break;
                case 13: RentalPrice6 = 750; break;
                case 14: RentalPrice6 = 900; break;
                case 16: RentalPrice6 = 950; break;
                case 18: RentalPrice6 = 950; break;
                case 19: RentalPrice6 = 1000; break;
                case 21: RentalPrice6 = 1050; break;
                case 23: RentalPrice6 = 1050; break;
                case 24: RentalPrice6 = 1100; break;
                case 26: RentalPrice6 = 1150; break;
                case 27: RentalPrice6 = 1150; break;
                case 29: RentalPrice6 = 1200; break;
                case 31: RentalPrice6 = 1275; break;
                case 32: RentalPrice6 = 1275; break;
                case 34: RentalPrice6 = 1400; break;
                case 37: RentalPrice6 = 1500; break;
                case 39: RentalPrice6 = 2000; break;
                default: RentalPrice6 = 0; break;
            }
            int Cost = 0;
            switch (i)
            {
                case 0: Cost = 0; break;
                case 1: Cost = 60; break;
                case 2: Cost = 0; break;
                case 3: Cost = 60; break;
                case 4: Cost = 0; break;
                case 5: Cost = 200; break;
                case 6: Cost = 100; break;
                case 7: Cost = 0; break;
                case 8: Cost = 100; break;
                case 9: Cost = 120; break;
                case 10: Cost = 00; break;
                case 11: Cost = 140; break;
                case 12: Cost = 150; break;
                case 13: Cost = 140; break;
                case 14: Cost = 140; break;
                case 15: Cost = 200; break;
                case 16: Cost = 180; break;
                case 17: Cost = 0; break;
                case 18: Cost = 180; break;
                case 19: Cost = 200; break;
                case 20: Cost = 0; break;
                case 21: Cost = 220; break;
                case 22: Cost = 0; break;
                case 23: Cost = 220; break;
                case 24: Cost = 240; break;
                case 25: Cost = 200; break;
                case 26: Cost = 260; break;
                case 27: Cost = 260; break;
                case 28: Cost = 150; break;
                case 29: Cost = 280; break;
                case 30: Cost = 0; break;
                case 31: Cost = 300; break;
                case 32: Cost = 300; break;
                case 33: Cost = 0; break;
                case 34: Cost = 320; break;
                case 35: Cost = 200; break;
                case 36: Cost = 00; break;
                case 37: Cost = 350; break;
                case 38: Cost = 0; break;
                case 39: Cost = 400; break;
            }//присвоение цены каждой клетке
            MapCell CELL = new MapCell(i + 1, GM, Cost, RentalPrice1,RentalPrice2,RentalPrice3,RentalPrice4,RentalPrice5,RentalPrice6);
            return CELL;
        }
        public int getCellX(int CellNumber)
        {

            return cells[CellNumber - 1].getX(); ;
        }

        public int getCellY(int CellNumber)
        {
            
            return cells[CellNumber - 1].getY(); ;
        }

        public int getCellWidth(int CellNumber)
        {
            return cells[CellNumber - 1].getWidth(); ;
        }

        public int getCellHeight(int CellNumber)
        {
            return cells[CellNumber - 1].getHeight();
        }

        public Color getCellColor(int CellNumber)
        {
            return cells[CellNumber-1].GetBackColor();
        }

        public int getCellOwner(int CellNumber)
        {
            return cells[CellNumber-1].GetOwner();
        }

        public void setCellOwner(int CellNumber, int PlayerNumber, Color CellColor)
        {
            cells[CellNumber - 1].SetOwner(PlayerNumber, CellColor);
        }

        public int getCellCost(int CellNumber)
        {
            return cells[CellNumber-1].getCost();
        }

        public int getCellRentalPrice(int CellNumber)
        {
           return cells[CellNumber-1].getRentalPrice();
        }

        public void setDepositeCell(int CellNumber, bool S)
        {
            cells[CellNumber - 1].setDepositeCell(S);
        }

        public bool getDepositeCell(int CellNumber)
        {
            return cells[CellNumber-1].getDepositeCell();
        }
        public void UpCellHouseLevel(int CellNumber)
        {
            cells[CellNumber - 1].UpHouseLevel();
            GMap.BuildHouses( CellNumber, cells[CellNumber-1].GetHouseLevel(), cells[CellNumber-1].getX(), cells[CellNumber-1].getY());
        }
        public void DownCellHouseLevel(int CellNumber)
        {
            GMap.DownHouses(CellNumber, cells[CellNumber - 1].GetHouseLevel());
            cells[CellNumber-1].DownHouseLevel();

        }
        public int GetCellHouseLevel(int CellNumber)
        {
            return cells[CellNumber-1].GetHouseLevel();
        }

        public void setCellUpgradeble(int CellNumber, bool S)
        {
            cells[CellNumber-1].setUpgradeble(S);
        }

        public bool getCellUpgradeble(int CellNumber)
        {
            return cells[CellNumber-1].getUpgradeble();
        }

        public void setCellRentalPrice(int CellNumber, int RentalPrice)
        {
            cells[CellNumber - 1].setRentalPrice(RentalPrice);
        }
    }
}

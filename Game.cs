using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Monopoly
{
    internal class Game
    {
        private GameMap GMap;
        private MapLogic MapL;
        private int CurrentPlayer = 0;
        private Random Rnd = new Random();
        private int Dice1 = 0;
        private int Dice2 = 0;
        private int Chance = 0;
        private Player[] Players;
        private int NumberOfPlayers;
        private int PlayerCell;
        private int NumberOfLosePlayers = 0;
        private bool GameEnd = false;
        private bool WinnerShow = false;
        public Game(GameMap GM, int numberOfPlayers)
        {
            GMap = GM;
            MapL = new MapLogic(GMap);
            NumberOfPlayers = numberOfPlayers;
            Players = new Player[NumberOfPlayers];
            Color[] PColors = new Color[NumberOfPlayers];
            PColors[0] = Color.FromArgb(255, 252, 0, 0);
            PColors[1] = Color.FromArgb(255,0, 160 , 224 );
            if(PColors.Length > 2)
            {
                PColors[2] = Color.FromArgb(255, 228 , 116 , 6);
                if(PColors.Length > 3)
                {
                    PColors[3] = Color.FromArgb(255, 57 , 171, 50 );
                }
            }
            for (int i = 0; i < Players.Length; i++)
            {
                Players[i] = new Player(i+1, GMap, PColors[i] );
            }

        }
        public void Update() {
            CheckGameEnd();
            SelectCurrentPlayer();
            DiceRoll();//случайные 2 числа от 1 до 6 
            DicePictureUpdate();
            Players[CurrentPlayer - 1].NextCell((Dice1 + Dice2));

            PlayerPositionUpdate();

            Players[CurrentPlayer - 1].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));//изменение фонового цвета игрока в соотв с клеткой
            GMap.setChanceLabelText("ШАНС");
            InteractionWithCell();

            SwithcByuButton();
            SwitchHouseBuildButton();
            SwithHouseDownButton();
            SwitchSellCellToPlayerButton();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            SwitchNextStepButton();
            GMap.UpdateTextPlayersMoney();
            UpdatePlayersFullActivePrice(CurrentPlayer);
            BankruptcyСheck();

        }
        private void RailwayRentalPriceUpdate()
        {
            int[] PLayerRailways = new int[NumberOfPlayers];
            
            for(int i = 1; i <= NumberOfPlayers; i++)
            {
                PLayerRailways[i - 1] = 0;
                if(MapL.getCellOwner(6) == i)
                {
                    PLayerRailways[i - 1] = PLayerRailways[i - 1] + 1;
                }
                if (MapL.getCellOwner(16) == i)
                {
                    PLayerRailways[i - 1] = PLayerRailways[i - 1] + 1;
                }
                if (MapL.getCellOwner(26) == i)
                {
                    PLayerRailways[i - 1] = PLayerRailways[i - 1] + 1;
                }
                if (MapL.getCellOwner(36) == i)
                {
                    PLayerRailways[i - 1] = PLayerRailways[i - 1] + 1;
                }
            }

            for (int i = 1; i <= NumberOfPlayers; i++)
            {
                if (MapL.getCellOwner(6) == i)
                {
                    MapL.setCellRentalPrice(6, (PLayerRailways[i - 1] * 25));
                }
                if (MapL.getCellOwner(16) == i)
                {
                    MapL.setCellRentalPrice(16, (PLayerRailways[i - 1] * 25));
                }
                if (MapL.getCellOwner(26) == i)
                {
                    MapL.setCellRentalPrice(26, (PLayerRailways[i - 1] * 25));
                }
                if (MapL.getCellOwner(36) == i)
                {
                    MapL.setCellRentalPrice(36, (PLayerRailways[i - 1] * 25));
                }
            }

        }
        private void UtilitiesRentalPriceUpdate()
        {
            if(MapL.getCellOwner(13) == MapL.getCellOwner(29))
            {
                MapL.setCellRentalPrice(13, (10 * (Dice1 + Dice2)));
                MapL.setCellRentalPrice(29, (10 * (Dice1 + Dice2)));
            }
            else
            {
                MapL.setCellRentalPrice(13, (4 * (Dice1 + Dice2)));
                MapL.setCellRentalPrice(29, (4 * (Dice1 + Dice2)));
            }
        }
        private void CheckGameEnd()
        {
            if (NumberOfPlayers == 2)
            {
                NumberOfLosePlayers = 0;
                if (Players[0].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[1].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (NumberOfLosePlayers > 0)
                {
                    GameEnd = true;
                }
            }
            if (NumberOfPlayers == 3)
            {
                NumberOfLosePlayers = 0;
                if (Players[0].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[1].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[2].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (NumberOfLosePlayers > 1)
                {
                    GameEnd = true;
                }
            }
            if (NumberOfPlayers == 4)
            {
                NumberOfLosePlayers = 0;
                if (Players[0].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[1].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[2].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (Players[3].getBankrupt() == true)
                {
                    NumberOfLosePlayers = NumberOfLosePlayers + 1;
                }
                if (NumberOfLosePlayers > 2)
                {
                    GameEnd = true;
                }
            }
            if (GameEnd == true)
            {
                if( WinnerShow == false)
                {
                    int WinnerNumber = 0;
                    int j = 1;
                    for(; j<= NumberOfPlayers; j++)
                    {
                        if (Players[j-1].getBankrupt() == false)
                        {
                            WinnerNumber = j;
                            GMap.WinnerShowBox(j);
                            break;
                        }
                    }

                    WinnerShow = true;
                }
            }
        }
        private void SelectCurrentPlayer()
        {

            CurrentPlayer = CurrentPlayer + 1;//переход хода к  следующему игроку
            if (CurrentPlayer > NumberOfPlayers)//переход хода к 1 игроку в случае если игроки закончились
            {
                CurrentPlayer = 1;
            }
            if(Players[CurrentPlayer-1].getBankrupt() == true)
            {
                SelectCurrentPlayer();
            }
        }
        private void BankruptcyСheck()
        {
            if (Players[CurrentPlayer - 1].getBankrupt() == false)
            {
                if ((Players[CurrentPlayer - 1].GetMoney() + (getFullPlayerCellsPrice(CurrentPlayer)/2)) < 0)
                {
                    Players[CurrentPlayer - 1].SetBankrupt(true);
                }
            }
            if (Players[CurrentPlayer - 1].getBankrupt() == true) {
                BankruptcyProcedure();
                Update();
                }

        }
        private void BankruptcyProcedure()
        {
            GMap.HideBankruptPlayerElements(CurrentPlayer);
            ZeroingCellsBuildings(CurrentPlayer);
            ZeroingCellsOwner(CurrentPlayer);
        }
        private void ZeroingCellsBuildings(int PlayerNumber)
        {
            for (int i = 1; i <= 40; i++)
            {
                if (MapL.getCellOwner(i) == PlayerNumber)
                {
                    if(MapL.GetCellHouseLevel(i) > 0)
                    for(; MapL.GetCellHouseLevel(i) > 0;)
                    {
                            MapL.DownCellHouseLevel(i);
                    }
                }
            }
        }
        private void ZeroingCellsOwner(int PlayerNumber)
        {
            Color BackColor = Color.FromArgb(255, 192, 255, 192);
            for (int i = 1; i<= 40; i++)
            {
                if(MapL.getCellOwner(i) == PlayerNumber)
                {
                    MapL.setCellOwner(i, 0,BackColor);
                    GMap.SetPanelBackColor(i, BackColor);
                }
            }
        }
        private void InteractionWithCell()
        {
            RailwayRentalPriceUpdate();
            UtilitiesRentalPriceUpdate();
            if ((MapL.getCellOwner(Players[CurrentPlayer - 1].getCell()) != CurrentPlayer) && (MapL.getCellOwner(Players[CurrentPlayer - 1].getCell()) >= 1 && MapL.getCellOwner(Players[CurrentPlayer - 1].getCell()) <= 4))//если ячейка принадлежит другому игрока списать арендную плату с него и добавить эти деньги на счёт другого игрока
            {
                Players[CurrentPlayer - 1].SubstractMoney(MapL.getCellRentalPrice(Players[CurrentPlayer - 1].getCell()));//списать арендную плату с игрока.
                Players[MapL.getCellOwner(Players[CurrentPlayer - 1].getCell()) - 1].AddMoney(MapL.getCellRentalPrice(Players[CurrentPlayer - 1].getCell()));//добавить уплаченную другим игроком арендную плату.
            }
            if (Players[CurrentPlayer - 1].getCell() == 5 )
            {
                Players[CurrentPlayer - 1].SubstractMoney(200);
            }
            if (Players[CurrentPlayer - 1].getCell() == 39)
            {
                Players[CurrentPlayer - 1].SubstractMoney(100);
            }
            if (Players[CurrentPlayer - 1].getCell() == 3 || Players[CurrentPlayer - 1].getCell() == 8 || Players[CurrentPlayer - 1].getCell() == 18 || Players[CurrentPlayer - 1].getCell() == 23 || Players[CurrentPlayer - 1].getCell() == 34 || Players[CurrentPlayer - 1].getCell() == 37)
            {
                Chance = Rnd.Next(1, 9);
                if(Chance == 1)
                {
                    Players[CurrentPlayer - 1].NextCell(3);
                    PlayerPositionUpdate();
                    GMap.setChanceLabelText("Пройдите 3 поля вперёд");
                }
                if (Chance == 2)
                {
                    Players[CurrentPlayer - 1].AddMoney(50);
                    GMap.setChanceLabelText(" Банк Платит вам дивиденды в размере 50");
                }
                if (Chance == 3)
                {
                    if(NumberOfPlayers == 2)
                    {
                        Players[CurrentPlayer - 1].SubstractMoney(50);
                        if(CurrentPlayer != 1)
                        {
                            Players[1 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].AddMoney(50);
                        }
                    }
                    if (NumberOfPlayers == 3)
                    {
                        Players[CurrentPlayer - 1].SubstractMoney(100);
                        if (CurrentPlayer != 1)
                        {
                            Players[1 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 3)
                        {
                            Players[3 - 1].AddMoney(50);
                        }
                    }
                    if(NumberOfPlayers == 4)
                    {
                        Players[CurrentPlayer - 1].SubstractMoney(150);
                        if (CurrentPlayer != 1)
                        {
                            Players[1 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 3)
                        {
                            Players[3 - 1].AddMoney(50);
                        }
                        if (CurrentPlayer != 4)
                        {
                            Players[4 - 1].AddMoney(50);
                        }
                    }
                    GMap.setChanceLabelText("Вас избрали председателем совета директоров - заплатите каждому игроку по 50");
                }
                if (Chance == 4)
                {
                    Players[CurrentPlayer - 1].SubstractMoney(15);
                    GMap.setChanceLabelText("Штраф за превышение скорости - 15");
                }
                if (Chance == 5)
                {
                    Players[CurrentPlayer - 1].AddMoney(100);
                    GMap.setChanceLabelText("Вы получаете в наследство 100");
                }
                if (Chance == 6)
                {
                    if (NumberOfPlayers == 2)
                    {
                        Players[CurrentPlayer - 1].AddMoney(10);
                        if (CurrentPlayer != 1)
                        {
                            Players[1 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].SubstractMoney(10);
                        }
                    }
                    if (NumberOfPlayers == 3)
                    {
                        Players[CurrentPlayer - 1].AddMoney(20);
                        if (CurrentPlayer != 1)
                        {
                            Players[1 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 3)
                        {
                            Players[3 - 1].SubstractMoney(10);
                        }

                    }
                    if (NumberOfPlayers == 4)
                    {
                        Players[CurrentPlayer - 1].AddMoney(30);
                        if (CurrentPlayer != 1)
                        {
                            Players[1 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 2)
                        {
                            Players[2 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 3)
                        {
                            Players[3 - 1].SubstractMoney(10);
                        }
                        if (CurrentPlayer != 4)
                        {
                            Players[4 - 1].SubstractMoney(10);
                        }
                    }
                    GMap.setChanceLabelText("Сегодня ваш день рождения - получите по 10 с каждого игрока");
                }
                if (Chance == 7)
                {
                    GoToPrison();
                    GMap.setChanceLabelText("Отправляйтесь в тюрьму  не проходя поле вперед и не получая 200");
                }
                if (Chance == 8)
                {
                    Players[CurrentPlayer - 1].SetCell(40);
                    PlayerPositionUpdate();
                    InteractionWithCell();
                    GMap.setChanceLabelText("Отправляйтесь на Ул.Арбат не проходя круг и не получая 200");
                }
            }
            if (Players[CurrentPlayer -1].getCell() == 31)
            {
                GoToPrison();
            }
        }

        private void GoToPrison()
        {
            Players[CurrentPlayer - 1].SetCell(11);
            int X = 0;
            int Y = 0;
            if (CurrentPlayer == 1)
            {
                X = 40;
                Y = 50;
            }
            if (CurrentPlayer == 2)
            {
                X = 80;
                Y = 50;
            }
            if (CurrentPlayer == 3)
            {
                X = 40;
                Y = 80;
            }
            if (CurrentPlayer == 4)
            {
                X = 80;
                Y = 80;
            }
            GMap.PlayerLocationUpdate(CurrentPlayer, 0+X, 771+Y);
            Players[CurrentPlayer - 1].SetPrison(2);
        }
        private void ConstructionPermit()
        {
            if ((MapL.getCellOwner(2) == MapL.getCellOwner(4)) &&(((MapL.getCellOwner(2) >= 1) && (MapL.getCellOwner(2) <=4)) && ((MapL.getCellOwner(4) >= 1) && (MapL.getCellOwner(4) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(2, true);
                MapL.setCellUpgradeble(4, true);
            } 
            else
            {
                MapL.setCellUpgradeble(2, false);
                MapL.setCellUpgradeble(4, false);
            }

            if (((MapL.getCellOwner(7) == MapL.getCellOwner(9)) && (MapL.getCellOwner(9) == MapL.getCellOwner(10))) && (((MapL.getCellOwner(7) >= 1) && (MapL.getCellOwner(7) <=4)) && ((MapL.getCellOwner(9) >= 1) && (MapL.getCellOwner(9) <= 4)) && ((MapL.getCellOwner(10) >= 1) && (MapL.getCellOwner(10) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(7, true);
                MapL.setCellUpgradeble(9, true);
                MapL.setCellUpgradeble(10, true);
            } 
            else
            {
                MapL.setCellUpgradeble(7, false);
                MapL.setCellUpgradeble(9, false);
                MapL.setCellUpgradeble(10, false);
            }

            if (((MapL.getCellOwner(12) == MapL.getCellOwner(14)) && (MapL.getCellOwner(14) == MapL.getCellOwner(15))) && (((MapL.getCellOwner(12) >= 1) && (MapL.getCellOwner(12) <= 4)) && ((MapL.getCellOwner(14) >= 1) && (MapL.getCellOwner(14) <= 4)) && ((MapL.getCellOwner(15) >= 1) && (MapL.getCellOwner(15) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(12, true);
                MapL.setCellUpgradeble(14, true);
                MapL.setCellUpgradeble(15, true);
            }
            else
            {
                MapL.setCellUpgradeble(12, false);
                MapL.setCellUpgradeble(14, false);
                MapL.setCellUpgradeble(15, false);
            }

            if (((MapL.getCellOwner(17) == MapL.getCellOwner(19)) && (MapL.getCellOwner(19) == MapL.getCellOwner(20))) && (((MapL.getCellOwner(17) >= 1) && (MapL.getCellOwner(17) <= 4)) && ((MapL.getCellOwner(19) >= 1) && (MapL.getCellOwner(19) <= 4)) && ((MapL.getCellOwner(20) >= 1) && (MapL.getCellOwner(20) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(17, true);
                MapL.setCellUpgradeble(19, true);
                MapL.setCellUpgradeble(20, true);
            }
            else
            {
                MapL.setCellUpgradeble(17, false);
                MapL.setCellUpgradeble(19, false);
                MapL.setCellUpgradeble(20, false);
            }

            if (((MapL.getCellOwner(22) == MapL.getCellOwner(24)) && (MapL.getCellOwner(24) == MapL.getCellOwner(25))) && (((MapL.getCellOwner(22) >= 1) && (MapL.getCellOwner(22) <= 4)) && ((MapL.getCellOwner(24) >= 1) && (MapL.getCellOwner(24) <= 4)) && ((MapL.getCellOwner(25) >= 1) && (MapL.getCellOwner(25) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(22, true);
                MapL.setCellUpgradeble(24, true);
                MapL.setCellUpgradeble(25, true);
            }
            else
            {
                MapL.setCellUpgradeble(22, false);
                MapL.setCellUpgradeble(24, false);
                MapL.setCellUpgradeble(25, false);
            }

            if (((MapL.getCellOwner(27) == MapL.getCellOwner(28)) && (MapL.getCellOwner(28) == MapL.getCellOwner(30))) && (((MapL.getCellOwner(27) >= 1) && (MapL.getCellOwner(27) <= 4)) && ((MapL.getCellOwner(28) >= 1) && (MapL.getCellOwner(28) <= 4)) && ((MapL.getCellOwner(30) >= 1) && (MapL.getCellOwner(30) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(27, true);
                MapL.setCellUpgradeble(28, true);
                MapL.setCellUpgradeble(30, true);
            }
            else
            {
                MapL.setCellUpgradeble(27, false);
                MapL.setCellUpgradeble(28, false);
                MapL.setCellUpgradeble(30, false);
            }

            if (((MapL.getCellOwner(32) == MapL.getCellOwner(33)) && (MapL.getCellOwner(33) == MapL.getCellOwner(35))) && (((MapL.getCellOwner(32) >= 1) && (MapL.getCellOwner(32) <= 4)) && ((MapL.getCellOwner(33) >= 1) && (MapL.getCellOwner(33) <= 4)) && ((MapL.getCellOwner(35) >= 1) && (MapL.getCellOwner(35) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(32, true);
                MapL.setCellUpgradeble(33, true);
                MapL.setCellUpgradeble(35, true);
            }
            else
            {
                MapL.setCellUpgradeble(32, false);
                MapL.setCellUpgradeble(33, false);
                MapL.setCellUpgradeble(35, false);
            }

            if ((MapL.getCellOwner(38) == MapL.getCellOwner(40)) && (((MapL.getCellOwner(38) >= 1) && (MapL.getCellOwner(38) <= 4)) && ((MapL.getCellOwner(40) >= 1) && (MapL.getCellOwner(40) <= 4))))//если владелец клеток одинаковый и при этом клетки не ничейные
            {
                MapL.setCellUpgradeble(38, true);
                MapL.setCellUpgradeble(40, true);
            }
            else
            {
                MapL.setCellUpgradeble(38, false);
                MapL.setCellUpgradeble(40, false);
            }

        }

        public void SwithcByuButton()
        {
            if (MapL.getCellOwner(Players[CurrentPlayer - 1].getCell()) != 0)
            {
                GMap.SwitchBuyButton(false);
            }
            else
            {
                GMap.SwitchBuyButton(true);
            }
        }
        public void SwitchHouseBuildButton()
        {
            ConstructionPermit();
            if ((MapL.getCellUpgradeble(GMap.getSelectedCellInRadioButton()) == true) && ( MapL.GetCellHouseLevel(GMap.getSelectedCellInRadioButton()) < 5) && (CurrentPlayer == MapL.getCellOwner(GMap.getSelectedCellInRadioButton())))
            {
                GMap.SwitchHouseBuildButton(true);
            }
            else
            {
                GMap.SwitchHouseBuildButton(false);
            }

        }

        public void SwithHouseDownButton() {
        if((MapL.GetCellHouseLevel(GMap.getSelectedCellInRadioButton()) > 0) && (CurrentPlayer == MapL.getCellOwner(GMap.getSelectedCellInRadioButton()))){
                GMap.SwitchHouseDownButton(true);
            }
            else
            {
                GMap.SwitchHouseDownButton(false);
            }
        }

        public void SwitchSellCellToPlayerButton()
        {
            if( (MapL.getCellOwner(GMap.getSelectedCellInRadioButton()) == CurrentPlayer) && (Players[GMap.getSelectedPlayerInRadiobutton()-1].GetMoney() > GMap.getSellToPlayerCellCost()) && (GMap.getSellToPlayerCellCost() >= getCellFullCost(GMap.getSelectedCellInRadioButton())) &&(CurrentPlayer != GMap.getSelectedPlayerInRadiobutton()))//кнопка активна если - 1. продающий игрок владеет клеткой 2. у покупающего игрока есть деньги для покупки за данную стоимость 3. цена продажи не меньше стиомости покупки клетки и всех построенных на ней зданий 
            {
                GMap.SwitchSellCellToPlayerButton(true);
            }
            else
            {
                GMap.SwitchSellCellToPlayerButton(false);
            }
        }

        public void SwithDepositeCellButton()
        {
            if ((MapL.getCellOwner(GMap.getSelectedCellInRadioButton()) == CurrentPlayer) && MapL.getDepositeCell(GMap.getSelectedCellInRadioButton()) == false)
            {
                GMap.SwitchDepositeCellButton(true);
            }
            else
            {
                GMap.SwitchDepositeCellButton(false);
            }

        }

        public void SwitchNextStepButton()
        {
            if (Players[CurrentPlayer-1].GetMoney() >= 0)
            {
                GMap.SwitchNextStepButton(true);
            }
            else
            {
                GMap.SwitchNextStepButton(false);
            }
        }

        public void SwithUnDepositeCellButton()
        {

            if ((MapL.getCellOwner(GMap.getSelectedCellInRadioButton()) == CurrentPlayer) && (MapL.getDepositeCell(GMap.getSelectedCellInRadioButton()) == true) && (Players[CurrentPlayer-1].GetMoney() >= MapL.getCellCost(GMap.getSelectedCellInRadioButton())))
            {
                GMap.SwitchUnDepositeCellButton(true);
            }
            else
            {
                GMap.SwitchUnDepositeCellButton(false);
            }

        }
        private int getCellFullCost(int CellNumber)
        {
            int FullCost = 0;
            FullCost = MapL.getCellCost(CellNumber);
            if(CellNumber < 11)
            {
               FullCost = FullCost + (MapL.GetCellHouseLevel(CellNumber) * 50);
            }

            if (CellNumber > 11 && CellNumber < 21)
            {
                FullCost = FullCost + (MapL.GetCellHouseLevel(CellNumber) * 100);
            }
            if (CellNumber > 21 && CellNumber < 31)
            {
                FullCost = FullCost + (MapL.GetCellHouseLevel(CellNumber) * 150);
            }
            if (CellNumber > 31 && CellNumber <= 40)
            {
                FullCost = FullCost + (MapL.GetCellHouseLevel(CellNumber) * 200);
            }
            return FullCost;
        }

        private int getFullPlayerCellsPrice(int PlayerNumber)
        {
            int FullCellsPrice = 0;
            for(int i = 1; i <=40; i++)
            {
                if(MapL.getCellOwner(i) == PlayerNumber)
                {
                    FullCellsPrice = FullCellsPrice + getCellFullCost(i);
                    if (MapL.getDepositeCell(i) == true)
                    {
                        FullCellsPrice = FullCellsPrice - MapL.getCellCost(i);
                    }
                }
            }
            return FullCellsPrice;
        }

        public void UpdatePlayersFullActivePrice(int PlayerNumber)
        {
            GMap.UpdateFullActivePrice(PlayerNumber, (getFullPlayerCellsPrice(PlayerNumber)/2));
        }
        private void PlayerPositionUpdate()//Вызывает метод формы для перемещения картинки фигурки игрока по игровому полю
        {
            PlayerCell = Players[CurrentPlayer-1].getCell();
            int CellX = MapL.getCellX(PlayerCell);
            int CellY = MapL.getCellY(PlayerCell);

            int X = 0;
            int Y = 0;
            if(CurrentPlayer == 2)
            {
                X = X+30;
            }
            if (CurrentPlayer == 3)
            {
               Y = Y + 30;
            }
            if (CurrentPlayer == 4)
            {
                X = X + 30;
                Y = Y + 30;
            }
            if (PlayerCell == 1 || PlayerCell == 11 || PlayerCell == 21 || PlayerCell == 31)
            {
                X = X + CellX + 55;
                Y = Y + CellY + 55;
            }
            if ( PlayerCell > 1 && PlayerCell < 11 ) {
                X = X + CellX;
                Y = Y + CellY +50;
            }
            if (PlayerCell > 11 && PlayerCell < 21)
            {
                X = X + CellX + 50;
                Y = Y + CellY;
            }
            if (PlayerCell > 21 && PlayerCell < 31)
            {
                X = X + CellX;
                Y = Y + CellY + 50;
            }
            if (PlayerCell > 31 && PlayerCell < 41)
            {
                X = X + CellX + 50;
                Y = Y + CellY;
            }
            GMap.PlayerLocationUpdate(CurrentPlayer, X , Y);
        }
        
        private void DiceRoll()//случайное число  от 1 до 6 (имитиация броска кубиков)
        {
            Dice1 = Rnd.Next(1,7);
            Dice2 = Rnd.Next(1,7);
        }

        private void DicePictureUpdate()//обновление картинок кубиков  соответственно выпавшим числам
        {
            GMap.DicePictureUpdate(Dice1,Dice2);
        }

        public void BuyCell()
        {
            int CurrCell = Players[CurrentPlayer - 1].getCell();
            if (Players[CurrentPlayer-1].GetMoney() > MapL.getCellCost(CurrCell)) {
                Players[CurrentPlayer-1].SubstractMoney(MapL.getCellCost(CurrCell));
                Players[CurrentPlayer-1].NewOwnCell(CurrCell);
                MapL.setCellOwner(CurrCell, CurrentPlayer, Players[CurrentPlayer - 1].GetBackColor());
                GMap.SetPanelBackColor(CurrCell, Players[CurrentPlayer-1].GetBackColor());
                GMap.SwitchBuyButton(false);
            }
            if (Players[0].getCell() == Players[CurrentPlayer-1].getCell()) {
                Players[0].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
            }
            if (Players[1].getCell() == Players[CurrentPlayer - 1].getCell())
            {
                Players[1].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
            }
            if (Players.Length > 2)
            {
                if (Players[2].getCell() == Players[CurrentPlayer - 1].getCell())
                {
                    Players[2].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                }
                if (Players.Length > 3)
                {
                    if (Players[3].getCell() == Players[CurrentPlayer - 1].getCell())
                    {
                        Players[3].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                    }
                }
            }
            SwitchHouseBuildButton();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            GMap.UpdateTextPlayersMoney();
            UpdatePlayersFullActivePrice(CurrentPlayer);
        }

        public void SellCellToPlayer()
        {
         if(GMap.getPlayerPermission() == true)
            {
                Players[CurrentPlayer-1].DeleteOwnCell(GMap.getSelectedCellInRadioButton());
                Players[GMap.getSelectedPlayerInRadiobutton() - 1].NewOwnCell(GMap.getSelectedCellInRadioButton());
                MapL.setCellOwner(GMap.getSelectedCellInRadioButton(), GMap.getSelectedPlayerInRadiobutton(), Players[GMap.getSelectedPlayerInRadiobutton() - 1].GetBackColor());
                GMap.SetPanelBackColor(GMap.getSelectedCellInRadioButton(), Players[GMap.getSelectedPlayerInRadiobutton() - 1].GetBackColor());
                Players[CurrentPlayer - 1].AddMoney(GMap.getSellToPlayerCellCost());
                Players[GMap.getSelectedPlayerInRadiobutton() - 1].SubstractMoney(GMap.getSellToPlayerCellCost());

                if (Players[0].getCell() == Players[CurrentPlayer - 1].getCell())
                {
                    Players[0].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                }
                if (Players[1].getCell() == Players[CurrentPlayer - 1].getCell())
                {
                    Players[1].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                }
                if (Players.Length > 2)
                {
                    if (Players[2].getCell() == Players[CurrentPlayer - 1].getCell())
                    {
                        Players[2].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                    }
                    if (Players.Length > 3)
                    {
                        if (Players[3].getCell() == Players[CurrentPlayer - 1].getCell())
                        {
                            Players[3].SetBackColor(MapL.getCellColor(Players[CurrentPlayer - 1].getCell()));
                        }
                    }
                }
                SwitchSellCellToPlayerButton();
                GMap.UpdateTextPlayersMoney();
                SwitchNextStepButton();
            }
            else
            {
            }
         
        }

        public int GetPlayerMoney(int PlayerNum)
        {
            if (PlayerNum - 1 <= Players.Length && PlayerNum > 0)
            {
                return Players[PlayerNum - 1].GetMoney();
            }
            else
            {
                return 0;
            }
        }

        public void UpHouse(int SelectedCell)
        {
            if(MapL.getCellUpgradeble(SelectedCell) == true)
            {
                if (SelectedCell < 11 && Players[CurrentPlayer-1].GetMoney() >= 50)
                {
                    Players[CurrentPlayer - 1].SubstractMoney(50);
                    MapL.UpCellHouseLevel(SelectedCell);
                }
                if (SelectedCell > 11 && SelectedCell < 21 && Players[CurrentPlayer - 1].GetMoney() >= 100)
                {
                    Players[CurrentPlayer - 1].SubstractMoney(100);
                    MapL.UpCellHouseLevel(SelectedCell);
                }
                if (SelectedCell > 21 && SelectedCell < 31 && Players[CurrentPlayer - 1].GetMoney() >= 150)
                {
                    Players[CurrentPlayer - 1].SubstractMoney(150);
                    MapL.UpCellHouseLevel(SelectedCell);
                }
                if (SelectedCell > 31 && SelectedCell <= 40 && Players[CurrentPlayer - 1].GetMoney() >= 200)
                {
                    Players[CurrentPlayer - 1].SubstractMoney(200);
                    MapL.UpCellHouseLevel(SelectedCell);
                }

            }
            GMap.UpdateTextPlayersMoney();
            SwithHouseDownButton();
            SwitchHouseBuildButton();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            UpdatePlayersFullActivePrice(CurrentPlayer);
        }

        public void DownHouse(int SelectedCell)
        {
            if (SelectedCell < 11)
            {
                Players[CurrentPlayer - 1].AddMoney(25);
                MapL.DownCellHouseLevel(SelectedCell);
            }
            if (SelectedCell > 11 && SelectedCell < 21)
            {
                Players[CurrentPlayer - 1].AddMoney(50);
                MapL.DownCellHouseLevel(SelectedCell);
            }
            if (SelectedCell > 21 && SelectedCell < 31)
            {
                Players[CurrentPlayer - 1].AddMoney(75);
                MapL.DownCellHouseLevel(SelectedCell);
            }
            if (SelectedCell > 31 && SelectedCell <= 40)
            {
                Players[CurrentPlayer - 1].AddMoney(100);
                MapL.DownCellHouseLevel(SelectedCell);
            }
            GMap.UpdateTextPlayersMoney();
            SwithHouseDownButton();
            SwitchHouseBuildButton();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            SwitchNextStepButton();
            UpdatePlayersFullActivePrice(CurrentPlayer);
        }

        public void DepositeCell()
        {
            if(MapL.getCellOwner(GMap.getSelectedCellInRadioButton()) == CurrentPlayer)
            {
                Players[CurrentPlayer - 1].AddMoney(MapL.getCellCost(GMap.getSelectedCellInRadioButton())/2);
                MapL.setDepositeCell(GMap.getSelectedCellInRadioButton(), true);
                GMap.AddDepositeCellNumberToListBox(CurrentPlayer, GMap.getSelectedCellInRadioButton());
            }
            GMap.UpdateTextPlayersMoney();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            SwitchNextStepButton();
            UpdatePlayersFullActivePrice(CurrentPlayer);
        }

        public void UnDepositeCell()
        {
            if ((MapL.getCellOwner(GMap.getSelectedCellInRadioButton()) == CurrentPlayer) && (Players[CurrentPlayer-1].GetMoney() >= MapL.getCellCost(GMap.getSelectedCellInRadioButton())))
            {
                Players[CurrentPlayer - 1].SubstractMoney(MapL.getCellCost(GMap.getSelectedCellInRadioButton()));
                MapL.setDepositeCell(GMap.getSelectedCellInRadioButton(), false);
                GMap.RemoveDepositeCellNumberFromListBox(CurrentPlayer, GMap.getSelectedCellInRadioButton());
            }
            GMap.UpdateTextPlayersMoney();
            SwithDepositeCellButton();
            SwithUnDepositeCellButton();
            UpdatePlayersFullActivePrice(CurrentPlayer);
        }
    }
}

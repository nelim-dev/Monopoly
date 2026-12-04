using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monopoly
{
    internal class Player
    {
        private int CurrentCell = 1;
        private int Number;
        private int Money = 1500;
        private int Prison = 0;
        private GameMap GMap;
        private bool Bankrupt = false;
        Color PlayerColor;
        bool[] OwnCells =  new bool[40];
        public Player(int number, GameMap GM, Color PColor)
        {
            PlayerColor= PColor;
            GMap = GM;
            Number = number;
            for(int i = 0; i< OwnCells.Length; i++)
            {
                OwnCells[i] = false;
            }
        }

        public void NextCell(int NumberOfSteps)
        {
            if (Prison > 0)
            {
                Prison = Prison - 1;
            }
            else
            {
                CurrentCell = CurrentCell + NumberOfSteps;
                if (CurrentCell > 40)
                {
                    CurrentCell = CurrentCell - 40;
                    this.AddMoney(200);
                }
            }
        }

        public void SetBankrupt(bool S)
        {
            Bankrupt = S;
        }

        public bool getBankrupt()
        {
            return Bankrupt;
        }

        public void SetPrison(int Steps)
        {
            Prison = Steps;
        }
        public void SetCell(int CellNumber)
        {
            CurrentCell = CellNumber;
        }

        public int getCell()
        {
            return CurrentCell;
        }

        public void SetBackColor(Color Color)
        {
            GMap.SetPlayerBackColor(Number, Color);
        }

        public void AddMoney(int M)
        {
            Money += M;
        }

        public void SubstractMoney(int M)
        {
            Money -= M;
        }

        public void NewOwnCell(int Number)
        {
            OwnCells[Number-1] = true;
        }

        public void DeleteOwnCell(int Number)
        {
            OwnCells[Number-1] = false;
        }
        public int GetMoney()
        {
            return Money;
        }

        public Color GetBackColor()
        {
            return PlayerColor;
        }
    }
}

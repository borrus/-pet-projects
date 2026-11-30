using System;
using System.Collections.Generic;

namespace MonopolyGame
{
    public class Board
    {
        public List<Cell> Cells { get; set; }

        public Board()
        {
            Cells = new List<Cell>
            {
                new StartCell("Старт"),
                new PropertyCell("Улица Ленина", 100, 10),
                new TaxCell("Налоговая инспекция", 200),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Пушкина", 120, 12),
                new JailCell("Тюрьма"),
                new PropertyCell("Улица Гоголя", 150, 15),
                new TaxCell("Подоходный налог", 100),
                new PropertyCell("Улица Чехова", 180, 18),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Достоевского", 200, 20),
                new PropertyCell("Улица Толстого", 220, 22),
                new TaxCell("Налог на роскошь", 150),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Тургенева", 240, 24),
                new JailCell("Тюрьма"),
                new PropertyCell("Улица Лермонтова", 260, 26),
                new TaxCell("Налоговая инспекция", 200),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Горького", 280, 28),
                new PropertyCell("Улица Маяковского", 300, 30),
                new PropertyCell("Улица Цветаевой", 320, 32),
                new TaxCell("Подоходный налог", 100),
                new PropertyCell("Улица Ахматовой", 340, 34),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Твардовского", 360, 36),
                new JailCell("Тюрьма"),
                new PropertyCell("Улица Симонова", 380, 38),
                new TaxCell("Налоговая инспекция", 200),
                new PropertyCell("Улица Блока", 400, 40),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Бунина", 420, 42),
                new PropertyCell("Улица Куприна", 440, 44),
                new TaxCell("Налог на роскошь", 150),
                new PropertyCell("Улица Рубцова", 460, 46),
                new ChanceCell("Шанс"),
                new PropertyCell("Улица Шолохова", 480, 48),
                new JailCell("Тюрьма"),
                new PropertyCell("Улица Есенина", 500, 50)
            };
        }

        public Cell GetCell(int position)
        {
            return Cells[position];
        }
    }
}
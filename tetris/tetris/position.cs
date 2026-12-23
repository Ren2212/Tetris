namespace tetris
{
    public class position
    {
        public int Row { get; set; }

        public int Column { get; set; }

        public position (int row, int column)
        { 
            Row = row;
            Column = column;
        }
    }
}

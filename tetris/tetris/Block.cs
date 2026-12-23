using System.Collections.Generic;

namespace tetris
{
    public abstract class Block
    {
        protected abstract position[][] Tiles { get; }
        protected abstract position StartOffset { get; }
        public abstract int Id { get; }

        private int rotationState;
        private position offset;

        public Block()
        { 
            offset = new position (StartOffset.Row, StartOffset.Column);
        }

        public IEnumerable<position> TilePosition()
        {
            foreach (position p in Tiles[rotationState])
            { 
                yield return new position (p.Row + offset.Row, p.Column + offset.Column);
            }
        }

        public void RotateCW()
        { 
            rotationState = (rotationState + 1) % Tiles.Length;
        }

        public void RotateCCW()
        { 
            if (rotationState == 0)
            {
                rotationState = Tiles.Length - 1;
            }
            else
            {
                rotationState--;
            }
        }

        public void Move(int rows, int columns)
        { 
            offset.Row += rows;
            offset.Column += columns;
        }

        public void Reset()
        {
            rotationState = 0;
            offset.Row = StartOffset.Row;
            offset.Column = StartOffset.Column;
        }
    }
}

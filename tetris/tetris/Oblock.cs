namespace tetris
{
    public class Oblock : Block
    {
        private readonly position[][] tiles = new position[][]
        {
            new position[] { new(0, 0), new(0, 1), new(1, 0), new(1, 1) },

        };

        public override int Id => 4;
        protected override position StartOffset => new position(0, 4);
        protected override position[][] Tiles => tiles;
    }
}

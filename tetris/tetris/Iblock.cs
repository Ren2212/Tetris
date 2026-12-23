namespace tetris
{
    public class Iblock : Block
    {
        private readonly position[][] tiles = new position[][]
        {
            new position[] { new(1,0), new(1,1), new(1,2), new(1,3) },
            new position[] { new(0,2), new(1,2), new(2,2), new(3,2) },
            new position[] { new(2,0), new(2,1), new(2,2), new(2,3) },
            new position[] { new(0,1), new(1,1), new(2,1), new(3,1) }
        };

        public override int Id => 1;
        protected override position StartOffset => new position(-1, 3);
        protected override position[][] Tiles => tiles;
    }
}

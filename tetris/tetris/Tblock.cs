namespace tetris
{
    public class TBlock : Block
    {
        protected readonly position[][] tiles = new position[][] {
            new position[] {new(0,1), new(1,0), new(1,1), new(1,2)},
            new position[] {new(0,1), new(1,1), new(1,2), new(2,1)},
            new position[] {new(1,0), new(1,1), new(1,2), new(2,1)},
            new position[] {new(0,1), new(1,0), new(1,1), new(2,1)}
        };
        public override int Id => 6;
        protected override position StartOffset => new position(0, 3);
        protected override position[][] Tiles => tiles;
    }
}

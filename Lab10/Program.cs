//Rect rect = new Rect(100, 200);
//rect.Print();
////rect.width = 100;
////rect.height = 200;
////Console.WriteLine(rect.width);
////Console.WriteLine(rect.height);
////Console.WriteLine(rect.Area());
////Console.WriteLine(rect.Perimetr());
////Console.WriteLine(rect.getWidth());
////Console.WriteLine(rect.getHeight());
////rect.setWidth(300);
////rect.setHeight(400);
//rect.Print();
//Rect rectDef = new Rect();
//rectDef.Print();
//rectDef.Width = 50;
//rectDef.Height = 150;
//rectDef.Print();
////Console.WriteLine(rectDef.Height);
////Console.WriteLine(rect.Area());
////Console.WriteLine(rect.Perimetr());
////Console.WriteLine(rect.getWidth());
////Console.WriteLine(rect.getHeight());
////double area=rect.width*rect.height;
////double perimetr=2*(rect.height+rect.width);
////Console.WriteLine(area);
////Console.WriteLine(perimetr);
//class Rect
//{
//    private double width;
//    public double Width
//    {
//        private get
//        {
//            return width;
//        }
//        set
//        {
//            if (value <= 0) Console.WriteLine("Ошибка!");
//            else width = value;
//        }
//    }
//    private double height;
//    public double Height
//    {
//        private get
//        {
//            return height;
//        }
//        set
//        {
//            if (value <= 0) Console.WriteLine("Ошибка!");
//            else height = value;
//        }
//    }
//    public Rect(double _width, double _height)
//    {
//        this.Width = _width;
//        this.Height = _height;
//    }
//    public Rect()
//    {
//        width = 10;
//        height = 10;
//    }
//    private double Area()
//    {
//        return width * height;
//    }
//    private double Perimetr()
//    {
//        return (width + height) * 2;
//    }
//    //private double getWidth()
//    //{
//    //    return width;
//    //}
//    //private double getHeight()
//    //{
//    //    return height;
//    //}
//    //public void setWidth(double _w)
//    //{
//    //    width = _w;
//    //}
//    //public void setHeight(double _h)
//    //{
//    //    height = _h;
//    //}
//    public void Print()
//    {
//        Console.WriteLine("Площадь:" + Area());
//        Console.WriteLine("Периметр:" + Perimetr());
//        Console.WriteLine("Ширина:" + Width);
//        Console.WriteLine("Высота:" + Height);
//    }
//}



// варик 5 да базовый
class Program
{
    static void Main(string[] args)
    {
        Console.Write("левая граница диапазона: ");
        double left = double.Parse(Console.ReadLine());

        Console.Write("правая граница диапазона: ");
        double right = double.Parse(Console.ReadLine());

        Range range = new Range(left, right);
        Console.WriteLine(range.GetInfo());

        Console.Write("введите число x: ");
        double x = double.Parse(Console.ReadLine());

        ExtendedRange extRange = new ExtendedRange(left, right, x);
        Console.WriteLine(extRange.GetInfo());
        Console.WriteLine(extRange.CheckBelonging());

        Console.ReadLine();
    }
}

class Range
{
    public double LeftBorder { get; set; }
    public double RightBorder { get; set; }

    public Range(double _left, double _right)
    {
        LeftBorder = _left;
        RightBorder = _right;
    }

    private double CalculateSquareOfLength()
    {
        double length = Math.Abs(RightBorder - LeftBorder);
        return Math.Pow(length, 2);
    }

    public string GetInfo()
    {
        return $"квадрат длины диапазона: {CalculateSquareOfLength()}";
    }
}

class ExtendedRange : Range
{
    public double X { get; set; }

    public ExtendedRange(double _left, double _right, double _x) : base(_left, _right)
    {
        X = _x;
    }

    public string CheckBelonging()
    {
        if (X >= LeftBorder && X <= RightBorder)
        {
            return $"число {X} принадлежит диапазону";
        }
        else
        {
            return $"число {X} не принадлежит диапазону";
        }
    }
}
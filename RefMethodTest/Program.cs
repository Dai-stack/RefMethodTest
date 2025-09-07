namespace RefMethodTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 5;

            Console.WriteLine(a);

            // 値渡し
            ModFigure(a);

            // 値は変わらない
            Console.WriteLine(a);

            // 参照渡し
            ModFigure(ref a);

            // 値が変わる
            Console.WriteLine(a);


            //★ C#では、string型は参照型ですが、refなしでメソッドに引数を渡すと，「値渡し」になります。
            // 値渡しの場合、（値をコピーして渡すので）メソッド内で引数strを書き換えても、呼び出し元のstrには影響しません。

            // string方は特殊で，それ以外はrefなしで渡しても参照渡しになります。
            // stringは参照型ですが、**イミュータブル（不変）**です。
            // 

            string str = "Hello";

            ModStr(str);

            Console.WriteLine(str);

            ModStr(ref str);

            Console.WriteLine(str);



            RefTest rt = new RefTest("猫");

            Console.WriteLine(rt.name);


            RefTest rt2 = new RefTest("犬");

            rt = rt2;

            Console.WriteLine(rt.name);
        }


        static void ModFigure(int a)
        {
            a = a * 2;
        }

        static void ModFigure(ref int a)
        {
            a = a * 2;
        }

        static void ModStr(string str)
        {
            str = str + " World";
        }

        static void ModStr(ref string str)
        {
            str = str + " World";
        }




    }

    internal class RefTest
    {

        public string name;

        public RefTest(string name)
        {
            this.name = name;
        }
    }
}

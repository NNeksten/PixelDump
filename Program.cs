using System;
using System.Threading.Tasks.Dataflow;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;

namespace MyProject 
{
    class Program 
    {

        
        static void Main() 
        {
            string mellstroy = "/home/nekit/Загрузки/меллстрой.bmp";
            string? imagePath = System.Console.ReadLine();
            if(imagePath == null)
            {
                System.Console.WriteLine("неправильный путь");
            }
            else if(imagePath == "1"){}
            imagePath = mellstroy;

            obrabotchik(imagePath);
        }

        static void obrabotchik(string path)
        {

            byte[] dump = File.ReadAllBytes(path); 

            Console.WriteLine(dump[10].ToString("X2"));
            System.Console.WriteLine(dump[10]);
            int offset = dump[10] + dump[11] * 256 + dump[12] * 65536 + dump[13] * 16777216;

            System.Console.WriteLine(offset);
            int offset2 = offset;

            //* с 18 байта 
            int weight = dump[18] + dump[19] * 256 + dump[20] * 65536 + dump[21] * 16777216;
            //* с 22 байта
            int top = dump[22] + dump[23] * 256 + dump[24] * 65536 + dump[25] * 16777216;

            bool weightKratno4 = false;
            if(weight * 3 % 4 == 0)
            {
                weightKratno4 = true;
            }
            

            List<Color> allPix = new List<Color>();
            if(dump[28] == 24 && dump[29] == 0) //* если формат bmp файла тру колор и 1 пиксель записывается в 3 бйта
            {
                byte[] pixByte = new byte[3];
                //! логика для изображений где строка пикселей в байтах умножить на 3 кратна 4 
                if (weightKratno4 == true) //* если длина 1 строки пикселей в байтах умноженая на 3 делится на 4 без остатка
                {
                    while (offset2 < dump.Length) 
                    {
                        for(int i = 0; i < 3; i++)
                        {
                            pixByte[i] = dump[offset2];
                            offset2++;
                        }
                        allPix.Add(Color.FromArgb(pixByte[2], pixByte[1], pixByte[0])); //* важно написать задом на перед
                        Array.Clear(pixByte, 0, pixByte.Length);
                    }
                }
                //! логика для изображений где строка пикселей в байтах умножить на 3 НЕ кратна 4
                if (weightKratno4 == false)
                {
                    int DataSize = weight * 3;
                    int padding = (4 - (weight * 3 % 4)) % 4;
                    for(int i = 0; i < top; i++)
                    {
                        for(int k = 0; k < DataSize; k += 3)
                        {
                            for(int j = 0; j < 3; j++)
                            {
                                pixByte[j] = dump[offset2];
                                offset2++;
                            }
                            allPix.Add(Color.FromArgb(pixByte[2], pixByte[1], pixByte[0])); //* важно написать задом на перед
                            Array.Clear(pixByte, 0, pixByte.Length);
                        }
                        offset2 += padding;
                    }
                } 
                for(int i = 0; i < allPix.Count; i++)
                System.Console.WriteLine(allPix[i]);
            }

            //! тут мы уже в allPix записали все пиксели
            File.WriteAllLines("pixels.txt", allPix.Select(c => c.ToString()));
        }

    }
}

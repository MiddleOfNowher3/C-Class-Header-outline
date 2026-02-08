using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CClassSetup
{
    internal class ClassSetup
    {
        //makes sure PDM are initialized
        public ClassSetup()
        {
            classStruct = "class";
            className = string.Empty;
            fileStruct = string.Empty;
        }

        //inputs name of .h file, Must have .h in it ex test.h
        public string ClassNameFormat(string name)
        {
            className = name;
            Format();
            return fileStruct;
        }

        //formats a basic framework for .h file
        private void Format()
        {
            string tempNme = TempName();
            classStruct += " " + tempNme + '\n' + '{' + '\n' + FUNC_PUBLIC + '\n' +
                tempNme + "();" + '\n' + '}';

            UpperCse();

            fileStruct += IF_STATEMENT + ' ' + className + '\n';
            fileStruct += DEFINE_STATEMENT + ' ' + className + "\n \n";
            fileStruct += "using namespace std; \n \n";
            fileStruct += classStruct + '\n';
            fileStruct += '\n' + END_STATEMENT;
        }

        //makes sure there is uppercase for ifndef and other parts
        private void UpperCse()
        {
            string temp = className;
            className = string.Empty;
            char period = '.';
            char replacement = '_';

            char ch = '\0';

            for (short i = 0; i < temp.Length; i++)
            {
                ch = char.ToUpper(temp[i]);

                if (ch == period)
                { //replaces . with _
                    ch = replacement;
                }

                className += ch.ToString();

            }//end of for
        }

        //removes .h from name
        private string TempName()
        {
            string temp = string.Empty;
            short i = 0;

            while (i < className.Length && className[i] != '.')
            {
                temp += className[i];
                i++;
            }
            return temp;
        }

        private const string IF_STATEMENT = "#ifndef";
        private const string DEFINE_STATEMENT = "#define";
        private const string END_STATEMENT = "#endif";
        private const string FUNC_PUBLIC = "public:";
        private string classStruct;
        private string className;
        private string fileStruct;
    }
}

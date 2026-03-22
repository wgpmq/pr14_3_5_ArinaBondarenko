using System.IO;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.Linq;

namespace pract14_2
{
    public partial class Form1 : Form
    {
        string file4 = "people_task4.txt";
        string fileNames = "surnames.txt";
        string fileAge = "ages_weights.txt";
        Queue<string> tasks = new Queue<string>();
        public Form1()
        {
            InitializeComponent();
        }

        class Person
        {
            public string surname;
            public string name;
            public string patronymic;
            public int age;
            public int weight;
            public override string ToString()
            {
                return surname + " " + name + " " + patronymic + " " + age + " " + weight;
            }
        }

        private void textBoxTask_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            lstOutput.Items.Clear();

            if (lstTasks.SelectedIndex == -1)
            {
                MessageBox.Show("выберите задание");
                return;

            }
            if (lstTasks.SelectedIndex == 0)
                Task3();
            if (lstTasks.SelectedIndex == 1)
                Task4();
            if (lstTasks.SelectedIndex == 2)
                Task5();
        }

        void Task3()
        {
            if (txtN.Text == "")
            {
                MessageBox.Show("введите n");
                return;
            }
            int n;
            if (!int.TryParse(txtN.Text, out n))
            {
                MessageBox.Show("введите число");
                return;
            }
            if (n <= 0)
            {
                MessageBox.Show("число дожно быть положительным");
                return;
            }
            Queue<int> numbers = new Queue<int>();

            for (int i = 1; i <= n; i++)
            {
                numbers.Enqueue(i);
            }
            lstOutput.Items.Add("числа из очереди: ");

            while (numbers.Count > 0)
            {
                int value = numbers.Dequeue();
                lstOutput.Items.Add(value);
            }
        }

        void Task4()
        {
            if (!File.Exists(file4))
            {
                File.WriteAllLines(file4, new string[]
                {
                    "Иванов Сергей Николаевич 21 64",
                    "Петров Игорь Юрьевич 45 88",
                    "Семёнов Михаил Алексеевич 20 70",
                    "Пиманов Александр Дмитриевич 53 101"
                });

                MessageBox.Show("файл создан");
            }
            List<Person> people = new List<Person>();

            string[] lines = File.ReadAllLines(file4);

            foreach (string line in lines)
            {
                string[] p = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                Person person = new Person();

                person.surname = p[0];
                person.name = p[1];
                person.patronymic = p[2];
                if (!int.TryParse(p[3], out person.age) || !int.TryParse(p[4], out person.weight))
                {
                    MessageBox.Show("ошибка формата данных в файле");
                }
                //person.age = int.Parse(p[3]);
                //person.weight = int.Parse(p[4]);


                people.Add(person);
            }

            lstOutput.Items.Add("люди младше 40: ");

            foreach (Person p in people)
            {
                if (p.age < 40)
                    lstOutput.Items.Add(p);
            }

            lstOutput.Items.Add("остальные: ");

            foreach (Person p in people)
            {
                if (p.age >= 40)
                    lstOutput.Items.Add(p);
            }
        }

        void Task5()
        {
            if (!File.Exists(fileNames) || !File.Exists(fileAge))
            {
                File.WriteAllLines(fileNames, new string[] {

                    "Иванов Сергей Николаевич",
                    "Петров Игорь Юрьевич",
                    "Семёнов Михаил Алексеевич",
                    "Пиманов Александр Дмитриевич"
                });

                File.WriteAllLines(fileAge, new string[] {

                    "21 64",
                    "45 88",
                    "20 70",
                    "53 101"
                });
                MessageBox.Show("файлы созданы");
            }
            string[] names = File.ReadAllLines(fileNames);
            string[] ages = File.ReadAllLines(fileAge);

            List<Person> people = new List<Person>();

            for (int i = 0; i < names.Length; i++)
            {
                string[] n = names[i].Split(' ');
                string[] a = ages[i].Split(' ');

                Person person = new Person();

                person.surname = n[0];
                person.name = n[1];
                person.patronymic = n[2];
                if (!int.TryParse(a[0], out person.age) || !int.TryParse(a[1], out person.weight))
                {
                    //MessageBox.Show("ошибка формата данных в файле");
                }

                people.Add(person);
            }

            List<Person> sorted = people.OrderBy(p => p.age).ToList();

            char currentLetter = ' ';

            foreach (Person p in sorted)
            {
                if (currentLetter != p.surname[0])
                {
                    currentLetter = p.surname[0];
                    lstOutput.Items.Add("Буква: " + currentLetter);
                }
                lstOutput.Items.Add(p);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstOutput.Items.Clear();
        }
    }
}
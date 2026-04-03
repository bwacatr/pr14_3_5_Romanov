using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < n_textbox.Text.Length; )
            {
                if (char.IsDigit(n_textbox.Text[i]) == false)
                {
                    n_textbox.Text = n_textbox.Text.Remove(i, 1);
                    n_textbox.SelectionStart = n_textbox.Text.Length;
                }
                else
                {
                    i++;
                }
            }

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (n_textbox.Text != "0" && n_textbox.Text != string.Empty)
            {


                Queue<int> queue = new Queue<int>();
                int n = int.Parse(n_textbox.Text);
                string bucket = "";

                for (int i = 1; i <= n; i++)
                {
                    queue.Enqueue(i);
                }

                listBox1.Items.Add($"Размерность очереди: {queue.Count}");
                listBox1.Items.Add($"Верхний элемент очереди: {queue.Peek()}");

                for (int i = 0; i < n; i++)
                {
                    bucket += queue.Dequeue() + " ";
                }


                listBox1.Items.Add($"Содержимое очереди: {bucket}");
                listBox1.Items.Add($"Новая размерность очереди: {queue.Count}");
            }
            else
            {
                MessageBox.Show("n не может быть 0");
            }
        }

        private void start_btn2_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();

            if (File.Exists("text.txt"))
            {


                using (StreamReader sr = File.OpenText("text.txt"))
                {
                    Queue<Person> peopleYoung = new Queue<Person>();
                    Queue<Person> peopleOld = new Queue<Person>();
                    while (!sr.EndOfStream)
                    {
                        
                        string[] strings = sr.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                        int.TryParse(strings[3], out int result1);
                        int.TryParse(strings[4], out int result2);

                        if (result1 != 0 && result2 != 0)
                        {
                            Person person = new Person(strings[0], strings[1], strings[2], result1, result2);

                            if (person.Age < 40)
                            {
                                peopleYoung.Enqueue(person);
                            }
                            else
                            {
                                peopleOld.Enqueue(person);
                            }



                        }

                        if (peopleYoung.Count > 0)
                        {
                            for (int i = 0; i <= peopleYoung.Count; i++)
                            {
                                Person person = peopleYoung.Dequeue();
                                listBox2.Items.Add($"{person.Name} {person.Surname} {person.Patronymic}. Возраст: {person.Age}; Вес: {person.Weight}");
                            }
                        }
                        if (peopleOld.Count > 0)
                        {
                            for (int i = 0; i <= peopleOld.Count; i++)
                            {
                                Person person = peopleOld.Dequeue();
                                listBox2.Items.Add($"{person.Name} {person.Surname} {person.Patronymic}. Возраст: {person.Age}; Вес: {person.Weight}");
                            }
                        }

                    }

                    
                        
                    



                }
            }
            else
            {
                MessageBox.Show("Файл text.txt не существует");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            listBox3.Items.Clear();

            if (File.Exists("text1.txt") && File.Exists("text2.txt"))
            {
                string[] fio = File.ReadAllLines("text1.txt");
                string[] data = File.ReadAllLines("text2.txt");

                Queue<Person> queue = new Queue<Person>();

                 for (int i = 0; i < fio.Length; i++)
                {
                    Person person = new Person("", "", "", 0, 0);

                    string[] newFio = fio[i].Split(' ');
                    string[] newData = data[i].Split(' ');
                    person.Name = newFio[0];
                    person.Surname = newFio[1];
                    person.Patronymic = newFio[2];
                    
                    int.TryParse(newData[0], out int result1);
                    int.TryParse(newData[1], out int result2);

                    if (result1 != 0 && result2 != 0)
                    {
                        person.Age = Convert.ToInt32(newData[0]);
                        person.Weight = Convert.ToInt32(newData[1]);

                        queue.Enqueue(person);
                    }
                }

                List<Person> ListPeople = queue.ToList();
                var groups = queue.GroupBy(x => x.Surname.StartsWith(x.Surname[0]));

                foreach (var group in groups)
                {
                    foreach (Person p in group.OrderBy(person => person.Age))
                    {
                        listBox3.Items.Add(p.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Файлы text1.txt и text2.txt не найдены");
            }    
        }
    }
}


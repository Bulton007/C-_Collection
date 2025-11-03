using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Array_Linklisted_Stack_Queue
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            
        }
        static Queue<string> Myqueue = new Queue<string>();
        static Queue<double> queue = new Queue<double>();
        static Stack<string> MyStack = new Stack<string>(); 
        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            string[] array = new string[] { "1D", "2D" };
            cboarray.Items.Clear(); 
            for(int i = 0; i<array.Length; i++)
            {
                cboarray.Items.Add(array[i]);
            }
            cboarray.Text = array[0];
            Myqueue.Enqueue("1.SUM");
            Myqueue.Enqueue("2.MULTIPLY");
            Myqueue.Enqueue("3.MAX");
            Myqueue.Enqueue("4.MIN");
            Myqueue.Enqueue("5.AVG");
            Myqueue.Enqueue("6.CLEAR");
            cbo_queue.Items.Clear();
            foreach(var qitem in Myqueue)
            {
                cbo_queue.Items.Add(qitem);
            }
            cbo_queue.SelectedIndex = 0;
            Myqueue.Clear();

            MyStack.Push("5.CLEAR");
            MyStack.Push("4.CONTAINS");
            MyStack.Push("3.PEEK");
            MyStack.Push("2.POP");
            MyStack.Push("1.PUSH");
            
            foreach (var sitem in MyStack)
            {
                cbo_stack.Items.Add(sitem);
            }
            cbo_stack.Text = MyStack.Pop();
            MyStack.Clear();
            
        }
        private void Array_1D(int row)
        {
            string str = "";
            int[] number = new int[row];
            for (int i = 0; i<row; i++)
            {
                number[i] += i;
                str += number[i] + Environment.NewLine; 
            }
            tresult_array.Text = str;

            
        }
        private void Array_2D(int row, int columns)
        {
            int[,] number = new int[row, columns];
            for(int i = 0; i<row; i++)
            {
                for (int j = 0; j<columns;j++)
                {
                    number[i, j] += j;
                }
            }
            for (int i = 0; i<row; i++)
            {
                tresult_array.Text = "R" + i + " ";
                for (int j = 0; j < columns; j++)
                {
                    tresult_array.Text += number[i, j].ToString();
                }
                tresult_array.Text = "\r\n";
            }
        }
        private void btn_array_view_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(trow.Text.Trim(), out int row))
            {
                MessageBox.Show("Please enter a valid number for rows.");
                return;
            }

            if (!int.TryParse(tcolumns.Text.Trim(), out int column))
            {
                MessageBox.Show("Please enter a valid number for columns.");
                return;
            }
            if (cboarray.Text == "1D")
            {
                Array_1D(row);
                return; 
            }
            else
            {
                Array_2D(row, column);
                return;
            }
        }
        private void btn_queue_view_Click(object sender, EventArgs e)
        {
            double item = double.Parse(t_items_queue.Text);
            Enqueue_Add(item);
            Display_All();
        }
        private void Push_Stack(string input_stack)
        {
            input_stack = t_input_stack.Text;
            if (input_stack == "")
            {
                MessageBox.Show("Invalid Values");
            }
            else
            {
                MyStack.Push(input_stack);
                t_input_stack.Clear();
            }
        }
        private void Pop_Stack()
        {
            string str = ""; 
            if (MyStack.Count > 0)
            {
                foreach(var sitem in MyStack)
                {
                    str += sitem + Environment.NewLine;
                }
                tresult_stack.Text = str;
                
            }
            else
            {
                MessageBox.Show("Stack is Empty");
            }
        }
        private void Peek_Stack()
        {
            if (MyStack.Count > 0)
            {
                tresult_stack.Text = MyStack.Peek();
            }
            else
            {
                MessageBox.Show("Stack is Empty");
            }
        }
        private void Contain_Stack(string input_stack)
        {
            input_stack = t_input_stack.Text;
            if (!MyStack.Contains(input_stack))
            {
                MessageBox.Show("Item In Stack Not Found");
            }
            else
            {
                MessageBox.Show("Successfully Found : ");
            }
        }
        private void Clear_Stack()
        {
            if (MyStack.Count > 0)
            {
                MyStack.Clear();
                MessageBox.Show("Stack Is Clear");
            }
            else
            {
                MessageBox.Show("Stack is Empty");
            }
        }
        private void Enqueue_Add(double item)
        {
            if (double.Parse(t_items_queue.Text) == 0.0)
            {
                MessageBox.Show("Please Enter ");
            }
            else
            {
                queue.Enqueue(item);
                t_items_queue.Clear();
            }

        }
        private void Display_All()
        {
            if (queue.Count > 0)
            {
                string str = "";
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;
                }
                tresult_queue.Text = str + Environment.NewLine;
            }
            else
            {
                MessageBox.Show("The Queue is Empty");
            }
        }
        private void btn_process_stack_Click(object sender, EventArgs e)
        {
            string text_input = t_input_stack.Text;
            string choice = cbo_stack.Text;
            switch (choice)
            {
                case "1.PUSH":
                    Push_Stack(text_input);
                    break;
                case "2.POP":
                    Pop_Stack();
                    break;
                case "3.PEEK":
                    Peek_Stack();
                    break;
                case "4.CONTAINS":
                    Contain_Stack(text_input);
                    break;
                case "5.CLEAR":
                    Clear_Stack();
                    break;
                default:
                    MessageBox.Show("Invalid Choice");
                    break;

            }
        }
        private void SUM_Queue()
        {
            if (queue.Count > 0)
            {
                string str = "";
                double num = 0.0;
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;
                    num += qitem;
                }
                tresult_queue.Text =str + "===========================" + Environment.NewLine + "SUM : " +  num.ToString();
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void MULTIPLY_Queue()
        {
            if (queue.Count > 0)
            {
                string str = "";
                double num = 1;
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;
                    num *= qitem;

                }
                tresult_queue.Text = str + "===========================" + Environment.NewLine + "SUM : " + num.ToString();
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void MAX_Queue()
        {
            if (queue.Count > 0)
            {
                string str = "";
                double num = queue.Max();
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;
                    
                }
                tresult_queue.Text = str + "===========================" + Environment.NewLine + "SUM : " + num.ToString();
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void MIN_Queue()
        {
            if (queue.Count > 0)
            {
                string str = "";
                double num = queue.Min();
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;

                }
                tresult_queue.Text = str + "===========================" + Environment.NewLine + "SUM : " + num.ToString();
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void AVG_Queue()
        {
            if (queue.Count > 0)
            {
                string str = "";
                double num = 0.0;
                foreach (var qitem in queue)
                {
                    str += qitem + Environment.NewLine;
                    num += qitem;
                }
                double avg = num / queue.Count();
                tresult_queue.Text = str + "===========================" + Environment.NewLine + "SUM : " + avg.ToString();
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void CLEAR_Queue()
        {
            if (queue.Count > 0)
            {
                queue.Clear();
                MessageBox.Show("Queue is CLear");
            }
            else
            {
                MessageBox.Show("Queue is Empty");
            }
        }
        private void btn_process_Click(object sender, EventArgs e)
        {
            
            string choice = cbo_queue.Text;
            switch (choice)
            {
                case "1.SUM":
                    SUM_Queue();
                    break;
                case "2.MULTIPLY":
                    MULTIPLY_Queue();
                    break;
                case "3.MAX":
                    MAX_Queue();
                    break;
                case "4.MIN":
                    MIN_Queue();
                    break;
                case "5.AVG":
                    AVG_Queue();
                    break;
                case "6.CLEAR":
                    CLEAR_Queue();
                    break;
                default:
                    MessageBox.Show("Invalid Choice");
                    break;

            }
        }
    }
}

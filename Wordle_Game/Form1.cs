namespace Wordle_Game
{
    public partial class Wordle_Game : Form
    {
        private string current = "";   // буквы, которые игрок набрал в текущей строке
        private int row = 0;
        private string secret = "";           // загаданное слово
        private bool gameOver = false;        // true, когда игра закончилась
        private Random rnd = new Random();    // генератор случайных чисел

        private string[] allWords = new string[0];       // допустимые слова (для проверки ввода)
        private string[] secretWords = new string[0];    // слова, которые можно загадать
        public Wordle_Game()
        {
            InitializeComponent();
           

            for (int i = 0; i < 6; i++)
            {
                dataGridViewGame.Rows.Add();
                dataGridViewGame.Rows[i].Height = 57;
            }
            dataGridViewGame.Width = 5 * 56 + 3;
            dataGridViewGame.Height = 6 * 57 + 1;
            dataGridViewGame.Left = (ClientSize.Width - dataGridViewGame.Width) / 2;
            dataGridViewGame.Top = 20;

            dataGridViewGame.SelectionChanged += (s, e) =>
            {
                dataGridViewGame.ClearSelection();
                dataGridViewGame.CurrentCell = null;
            };

            dataGridViewGame.Enter += (s, e) => ActiveControl = null;

            dataGridViewGame.ClearSelection();

            if (LoadWords())
                StartNewGame();
            else
                gameOver = true;     // слов нет: ввод закрыт, игра не стартует
        }
            

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void CheckWord()
        {
            // 1. Проверки перед началом
            if (current.Length < 5)
            {
                MessageBox.Show("Нужно 5 букв");
                return;
            }
            if (Array.IndexOf(allWords, current) < 0 && Array.IndexOf(secretWords, current) < 0)
            {
                MessageBox.Show("Нет такого слова");
                return;
            }

            // 2. state[i]: 0 - серая, 1 - жёлтая, 2 - зелёная (по умолчанию все 0)
            int[] state = new int[5];

            // копия загаданного слова: из неё будем вычёркивать буквы, уже учтённые в подсказках
            char[] left = secret.ToCharArray();

            // 3. Первый проход: зелёные (буква на своём месте)
            for (int i = 0; i < 5; i++)
            {
                if (current[i] == secret[i])
                {
                    state[i] = 2;
                    left[i] = '*';          // вычёркиваем эту букву
                }
            }

            // 4. Второй проход: жёлтые (буква есть в слове, но не на своём месте)
            for (int i = 0; i < 5; i++)
            {
                if (state[i] == 2) continue;                 // зелёные пропускаем
                int pos = Array.IndexOf(left, current[i]);   // ищем букву среди оставшихся
                if (pos >= 0)
                {
                    state[i] = 1;
                    left[pos] = '*';        // вычёркиваем, чтобы не засчитать дважды
                }
            }

            // 5. Красим клетки текущей строки
            for (int i = 0; i < 5; i++)
            {
                Color color;
                if (state[i] == 2) color = Color.FromArgb(106, 168, 100);        // зелёный
                else if (state[i] == 1) color = Color.FromArgb(201, 180, 88);    // жёлтый
                else color = Color.FromArgb(120, 124, 126);                      // серый

                DataGridViewCell cell = dataGridViewGame.Rows[row].Cells[i];
                cell.Style.BackColor = color;
                cell.Style.ForeColor = Color.White;
            }

            // 6. Победа, поражение или следующая попытка
            if (current == secret)
            {
                gameOver = true;
                dataGridViewGame.Refresh();
                AskNewGame("Победа!");
            }
            else if (row == 5)
            {
                gameOver = true;
                dataGridViewGame.Refresh();
                AskNewGame("Поражение. Слово: " + secret.ToUpper());
            }
            else
            {
                row++;
                current = "";
            }
        }
        // Читает оба файла в массивы; возвращает true, если всё загрузилось
        private bool LoadWords()
        {
            string pathValid = Path.Combine(Application.StartupPath, "Words_All.txt");
            string pathAnswers = Path.Combine(Application.StartupPath, "Words_Answers.txt");

            if (!File.Exists(pathValid) || !File.Exists(pathAnswers))
            {
                MessageBox.Show("Не найдены файлы Words_All.txt и Words_Answers.txt рядом с программой.");
                return false;
            }

            allWords = File.ReadAllLines(pathValid);        // каждая строка файла = одно слово
            secretWords = File.ReadAllLines(pathAnswers);
            return secretWords.Length > 0;
        }
        private void StartNewGame()
        {
            secret = secretWords[rnd.Next(secretWords.Length)];   // у массива свойство Length, а не Count  // новое случайное слово
            this.Text = secret;                       // ВРЕМЕННО: ответ в заголовке
            current = "";                             // набранных букв нет
            row = 0;                                  // снова первая строка
            gameOver = false;                         // ввод разрешён

            // очищаем все 30 клеток: 6 строк по 5 клеток
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    dataGridViewGame.Rows[r].Cells[c].Value = "";                            // стираем букву
                    dataGridViewGame.Rows[r].Cells[c].Style = new DataGridViewCellStyle();   // сбрасываем цвета
                }
            }
            dataGridViewGame.ClearSelection();
        }
        private void AskNewGame(string message)
        {
            DialogResult result = MessageBox.Show(
                message + "\nСыграть ещё раз?",
                "Конец игры",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
                StartNewGame();
        }

        private void Wordle_Game_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            if (gameOver) return;

            char ch = char.ToLower(e.KeyChar);
            if (ch == 'ё') ch = 'е';

            if (ch == '\b')
            {
                if (current.Length > 0)
                {
                    current = current.Substring(0, current.Length - 1);
                    dataGridViewGame.Rows[row].Cells[current.Length].Value = "";
                }
            }
            else if (ch == '\r')
            {
                CheckWord();
            }
            else if (ch >= 'а' && ch <= 'я')
            {
                if (current.Length < 5)
                {
                    dataGridViewGame.Rows[row].Cells[current.Length].Value = ch.ToString().ToUpper();
                    current += ch;

                }
            }
        }
    }
}

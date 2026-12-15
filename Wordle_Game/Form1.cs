namespace Wordle_Game
{
    public partial class Wordle_Game : Form
    {
        private string current = "";   // буквы, которые игрок набрал в текущей строке
        private int row = 0;
        private string secret = "";           // загаданное слово
        private bool gameOver = false;        // true, когда игра закончилась
        private Random rnd = new Random();    // генератор случайных чисел

        // временный список слов
        private string[] words =
        {
        "арбуз", "берег", "билет", "ветер", "волна", "время", "герой", "голос",
        "город", "гроза", "дверь", "дождь", "земля", "книга", "кошка", "лампа",
        "метро", "месяц", "осень", "песок", "почта", "птица", "радио", "речка",
        "слово", "стена", "трава", "туман", "улица", "школа", "экран", "ягода"
        };
        public Wordle_Game()
        {
            InitializeComponent();
            secret = words[rnd.Next(words.Length)];   // случайное слово из списка
            Text = secret;                       // ВРЕМЕННО: показываем ответ в заголовке для проверки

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
            if (Array.IndexOf(words, current) < 0)      // слова нет в списке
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
                MessageBox.Show("Победа!");
            }
            else if (row == 5)
            {
                gameOver = true;
                MessageBox.Show("Поражение. Слово: " + secret.ToUpper());
            }
            else
            {
                row++;
                current = "";
            }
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

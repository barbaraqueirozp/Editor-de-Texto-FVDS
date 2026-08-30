using System;
using System.IO;
using System.Security;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Editor_de_Texto_FVDS
{
    public partial class Form1 : Form
    {
        public string nomeArquivo;

        public Form1()
        {
            InitializeComponent();
            this.nomeArquivo = "";
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Criada por Barbara Pereira",
                "Editor de Texto p/ aula de FVDS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void salvarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(saveFile.FileName, FileMode.Create);
                StreamWriter escrever = new StreamWriter(fs);

                escrever.Write(Texto.Text);
                escrever.Close();

                toolStripStatusLabel1.Text = "Arquivo salvo com sucesso!";
                this.nomeArquivo = saveFile.FileName;
                this.Text = "Editor de Texto - [ " + this.nomeArquivo + " ]";
            }
        }

        private void Texto_TextChanged(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text =
                "O arquivo foi alterado, não se esqueça de salvá-lo!";
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (toolStripStatusLabel1.Text.Equals("Não salvo"))
            {
                DialogResult resultado;

                resultado = MessageBox.Show(
                    "Arquivo não salvo. Deseja continuar sem salvar?",
                    "Pergunta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    AbrirArquivo();
                }
            }
            else
            {
                AbrirArquivo();
            }
        }

        private void AbrirArquivo()
        {
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Texto.Clear();

                    StreamReader sr = new StreamReader(openFile.FileName);
                    Texto.Text = sr.ReadToEnd();
                    sr.Close();

                    this.nomeArquivo = openFile.FileName;
                    this.Text = "Editor de Texto - [ " + this.nomeArquivo + " ]";

                    toolStripStatusLabel1.Text = "Arquivo aberto com sucesso!";
                }
                catch (SecurityException ex)
                {
                    MessageBox.Show(
                        "Erro de segurança!\n\nDetalhes: " + ex.Message
                    );
                }
            }
        }

        private void salvarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!this.nomeArquivo.Equals(""))
            {
                FileStream fs = new FileStream(this.nomeArquivo, FileMode.Create);
                StreamWriter escrever = new StreamWriter(fs);

                escrever.Write(Texto.Text);
                escrever.Close();

                toolStripStatusLabel1.Text = "Arquivo salvo com sucesso!";
                this.Text = "Editor de Texto - [ " + this.nomeArquivo + " ]";
            }
            else
            {
                salvarComoToolStripMenuItem_Click(sender, e);
            }
        }

        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (toolStripStatusLabel1.Text.Equals("Não salvo"))
            {
                DialogResult resultado;

                resultado = MessageBox.Show(
                    "Arquivo não salvo. Deseja continuar sem salvar?",
                    "Pergunta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    Texto.Clear();
                    this.nomeArquivo = "";
                    this.Text = "Editor de Texto";
                    toolStripStatusLabel1.Text = "Novo arquivo criado!";
                }
            }
            else
            {
                Texto.Clear();
                this.nomeArquivo = "";
                this.Text = "Editor de Texto";
                toolStripStatusLabel1.Text = "Não salvo";
            }
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Texto.Copy();
        }

        private void colarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Texto.Paste();
        }

        private void recortarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Texto.Cut();
        }
    }
}
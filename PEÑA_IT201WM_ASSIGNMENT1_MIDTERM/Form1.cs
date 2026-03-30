using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PEÑA_IT201WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ClearGroupBox(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
                else
                {
                    ClearGroupBox(c);
                }
            }
        }

         private void lblPrelimAssign_Click(object sender, EventArgs e)
         {

         }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearGroupBox(groupBox1);
            ClearGroupBox(groupBox2);
            ClearGroupBox(groupBox3);
            ClearGroupBox(groupBox4);
            ClearGroupBox(groupBox5);
            ClearGroupBox(groupBox6);
            ClearGroupBox(groupBox7);
            ClearGroupBox(groupBox8);
            ClearGroupBox(groupBox9);
            ClearGroupBox(groupBox10);
            ClearGroupBox(groupBox11);
            ClearGroupBox(groupBox12);
            ClearGroupBox(groupBox13);
            ClearGroupBox(groupBox14);
            ClearGroupBox(groupBox15);
            txtPrelimGrade.Clear();
            txtMidtermGrade.Clear();
            txtFinalsGrade.Clear();
            lblFinalGrade.Text = "";
        }

        private void btnGrade_Click(object sender, EventArgs e)
        {
            try
            {
                double[] pS = {
            double.Parse(txtPrelimAssign1Score.Text),
            double.Parse(txtPrelimAssign2Score.Text),
            double.Parse(txtPrelimSw1Score.Text),
            double.Parse(txtPrelimSw2Score.Text),
            double.Parse(txtPrelimReci1Score.Text),
            double.Parse(txtPrelimReci2Score.Text)
        };

                double[] pT = {
            double.Parse(txtPrelimAssign1Total.Text),
            double.Parse(txtPrelimAssign2Total.Text),
            double.Parse(txtPrelimSw1Total.Text),
            double.Parse(txtPrelimSw2Total.Text),
            double.Parse(txtPrelimReci1Total.Text),
            double.Parse(txtPrelimReci2Total.Text)
        };

                for (int i = 0; i < pS.Length; i++)
                {
                    if (pS[i] > pT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (pS[i] < 0 || pT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    pS[i] = (pS[i] / pT[i]) * 60 + 40;
                }

                double pClass = 0;
                for (int i = 0; i < pS.Length; i++) pClass += pS[i];
                pClass /= 6;

                double[] pLS = {
            double.Parse(txtPrelimLab1Score.Text),
            double.Parse(txtPrelimLab2Score.Text),
            double.Parse(txtPrelimLab3Score.Text),
            double.Parse(txtPrelimLab4Score.Text)
        };

                double[] pLT = {
            double.Parse(txtPrelimLab1Total.Text),
            double.Parse(txtPrelimLab2Total.Text),
            double.Parse(txtPrelimLab3Total.Text),
            double.Parse(txtPrelimLab4Total.Text)
        };

                for (int i = 0; i < pLS.Length; i++)
                {
                    if (pLS[i] > pLT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (pLS[i] < 0 || pLT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    pLS[i] = (pLS[i] / pLT[i]) * 60 + 40;
                }

                double pLab = 0;
                for (int i = 0; i < pLS.Length; i++) pLab += pLS[i];
                pLab /= 4;


                double[] pQS = {
            double.Parse(txtPrelimQuiz1Score.Text),
            double.Parse(txtPrelimQuiz2Score.Text),
            double.Parse(txtPrelimQuiz3Score.Text)
        };

                double[] pQT = {
            double.Parse(txtPrelimQuiz1Total.Text),
            double.Parse(txtPrelimQuiz2Total.Text),
            double.Parse(txtPrelimQuiz3Total.Text)
        };

                for (int i = 0; i < pQS.Length; i++)
                {
                    if (pQS[i] > pQT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (pQS[i] < 0 || pQT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    pQS[i] = (pQS[i] / pQT[i]) * 60 + 40;
                }

                double pQuiz = 0;
                for (int i = 0; i < pQS.Length; i++) pQuiz += pQS[i];
                pQuiz /= 3;

                double[] pLES = {
            double.Parse(txtPrelimLabExam1Score.Text),
            double.Parse(txtPrelimLabExam2Score.Text)
        };

                double[] pLET = {
            double.Parse(txtPrelimLabExam1Total.Text),
            double.Parse(txtPrelimLabExam2Total.Text)
        };

                for (int i = 0; i < pLES.Length; i++)
                {
                    if (pLES[i] > pLET[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (pLES[i] < 0 || pLET[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    pLES[i] = (pLES[i] / pLET[i]) * 60 + 40;
                }

                double pLabExam = (pLES[0] + pLES[1]) / 2;

                double pExam = double.Parse(txtPrelimExamScore.Text);
                double pExamT = double.Parse(txtPrelimExamTotal.Text);

                if (pExam > pExamT)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }
                else if (pExam < 0 || pExamT < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }

                double pWritten = (pExam / pExamT) * 60 + 40;

                double prelim =
                (pClass * 0.10) +
                (pLab * 0.10) +
                (pQuiz * 0.20) +
                (pLabExam * 0.20) +
                (pWritten * 0.40);

                double[] mS = {
            double.Parse(txtMidtermAssign1Score.Text),
            double.Parse(txtMidtermAssign2Score.Text),
            double.Parse(txtMidtermSw1Score.Text),
            double.Parse(txtMidtermSw2Score.Text),
            double.Parse(txtMidtermReci1Score.Text),
            double.Parse(txtMidtermReci2Score.Text)
        };

                double[] mT = {
            double.Parse(txtMidtermAssign1Total.Text),
            double.Parse(txtMidtermAssign2Total.Text),
            double.Parse(txtMidtermSw1Total.Text),
            double.Parse(txtMidtermSw2Total.Text),
            double.Parse(txtMidtermReci1Total.Text),
            double.Parse(txtMidtermReci2Total.Text)
        };

                for (int i = 0; i < mS.Length; i++)
                {
                    if (mS[i] > mT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (mS[i] < 0 || mT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    mS[i] = (mS[i] / mT[i]) * 60 + 40;
                }

                double mClass = 0;
                for (int i = 0; i < mS.Length; i++) mClass += mS[i];
                mClass /= 6;

                double[] mLS = {
            double.Parse(txtMidtermLab1Score.Text),
            double.Parse(txtMidtermLab2Score.Text),
            double.Parse(txtMidtermLab3Score.Text),
            double.Parse(txtMidtermLab4Score.Text)
        };

                double[] mLT = {
            double.Parse(txtMidtermLab1Total.Text),
            double.Parse(txtMidtermLab2Total.Text),
            double.Parse(txtMidtermLab3Total.Text),
            double.Parse(txtMidtermLab4Total.Text)
        };

                for (int i = 0; i < mLS.Length; i++)
                {
                    if (mLS[i] > mLT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (mLS[i] < 0 || mLT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    mLS[i] = (mLS[i] / mLT[i]) * 60 + 40;
                }

                double mLab = 0;
                for (int i = 0; i < mLS.Length; i++) mLab += mLS[i];
                mLab /= 4;

                double[] mQS = {
            double.Parse(txtMidtermQuiz1Score.Text),
            double.Parse(txtMidtermQuiz2Score.Text),
            double.Parse(txtMidtermQuiz3Score.Text)
        };

                double[] mQT = {
            double.Parse(txtMidtermQuiz1Total.Text),
            double.Parse(txtMidtermQuiz2Total.Text),
            double.Parse(txtMidtermQuiz3Total.Text)
        };

                for (int i = 0; i < mQS.Length; i++)
                {
                    if (mQS[i] > mQT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (mQS[i] < 0 || mQT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    mQS[i] = (mQS[i] / mQT[i]) * 60 + 40;
                }

                double mQuiz = 0;
                for (int i = 0; i < mQS.Length; i++) mQuiz += mQS[i];
                mQuiz /= 3;

                double[] mLES = {
            double.Parse(txtMidtermLabExam1Score.Text),
            double.Parse(txtMidtermLabExam2Score.Text)
        };

                double[] mLET = {
            double.Parse(txtMidtermLabExam1Total.Text),
            double.Parse(txtMidtermLabExam2Total.Text)
        };

                for (int i = 0; i < mLES.Length; i++)
                {
                    if (mLES[i] > mLET[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (mLES[i] < 0 || mLET[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    mLES[i] = (mLES[i] / mLET[i]) * 60 + 40;
                }

                double mLabExam = (mLES[0] + mLES[1]) / 2;

                double mExam = double.Parse(txtMidtermExamScore.Text);
                double mExamT = double.Parse(txtMidtermExamTotal.Text);

                if (mExam > mExamT)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }
                else if (mExam < 0 || mExamT < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }

                double mWritten = (mExam / mExamT) * 60 + 40;

                double midterm =
                (mClass * 0.10) +
                (mLab * 0.10) +
                (mQuiz * 0.20) +
                (mLabExam * 0.20) +
                (mWritten * 0.40);

                double[] fS = {
            double.Parse(txtFinalsAssign1Score.Text),
            double.Parse(txtFinalsAssign2Score.Text),
            double.Parse(txtFinalsSw1Score.Text),
            double.Parse(txtFinalsSw2Score.Text),
            double.Parse(txtFinalsReci1Score.Text),
            double.Parse(txtFinalsReci2Score.Text)
        };

                double[] fT = {
            double.Parse(txtFinalsAssign1Total.Text),
            double.Parse(txtFinalsAssign2Total.Text),
            double.Parse(txtFinalsSw1Total.Text),
            double.Parse(txtFinalsSw2Total.Text),
            double.Parse(txtFinalsReci1Total.Text),
            double.Parse(txtFinalsReci2Total.Text)
        };

                for (int i = 0; i < fS.Length; i++)
                {
                    if (fS[i] > fT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (fS[i] < 0 || fT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    fS[i] = (fS[i] / fT[i]) * 60 + 40;
                }

                double fClass = 0;
                for (int i = 0; i < fS.Length; i++) fClass += fS[i];
                fClass /= 6;

                double[] fLS = {
            double.Parse(txtFinalsLab1Score.Text),
            double.Parse(txtFinalsLab2Score.Text),
            double.Parse(txtFinalsLab3Score.Text),
            double.Parse(txtFinalsLab4Score.Text)
        };

                double[] fLT = {
            double.Parse(txtFinalsLab1Total.Text),
            double.Parse(txtFinalsLab2Total.Text),
            double.Parse(txtFinalsLab3Total.Text),
            double.Parse(txtFinalsLab4Total.Text)
        };

                for (int i = 0; i < fLS.Length; i++)
                {
                    if (fLS[i] > fLT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (fLS[i] < 0 || fLT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    fLS[i] = (fLS[i] / fLT[i]) * 60 + 40;
                }

                double fLab = 0;
                for (int i = 0; i < fLS.Length; i++) fLab += fLS[i];
                fLab /= 4;

                double[] fQS = {
            double.Parse(txtFinalsQuiz1Score.Text),
            double.Parse(txtFinalsQuiz2Score.Text),
            double.Parse(txtFinalsQuiz3Score.Text)
        };

                double[] fQT = {
            double.Parse(txtFinalsQuiz1Total.Text),
            double.Parse(txtFinalsQuiz2Total.Text),
            double.Parse(txtFinalsQuiz3Total.Text)
        };

                for (int i = 0; i < fQS.Length; i++)
                {
                    if (fQS[i] > fQT[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }
                    else if (fQS[i] < 0 || fQT[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    fQS[i] = (fQS[i] / fQT[i]) * 60 + 40;
                }

                double fQuiz = 0;
                for (int i = 0; i < fQS.Length; i++) fQuiz += fQS[i];
                fQuiz /= 3;

                double pres = double.Parse(txtPresentationScore.Text);
                double presT = double.Parse(txtPresentationTotal.Text);
                double manu = double.Parse(txtManuscriptScore.Text);
                double manuT = double.Parse(txtManuscriptTotal.Text);

                if (pres > presT || manu > manuT)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                double presentation = (pres / presT) * 60 + 40;
                double manuscript = (manu / manuT) * 60 + 40;
                double finalProject = (presentation + manuscript) / 2;

                double fWritten = (mExam / mExamT) * 60 + 40;

                double finals =
                (fClass * 0.05) +
                (fLab * 0.10) +
                (fQuiz * 0.20) +
                (finalProject * 0.25) +
                (fWritten * 0.40);

                double finalGrade =
                (prelim * 0.33) +
                (midterm * 0.33) +
                (finals * 0.33);

                txtPrelimGrade.Text = prelim.ToString("F2");
                txtMidtermGrade.Text = midterm.ToString("F2");
                txtFinalsGrade.Text = finals.ToString("F2");
                lblFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }
        }
    }
}

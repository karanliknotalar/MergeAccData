using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MergeAccData
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private readonly List<ZData> _data = new List<ZData>();

        private void ProcessData()
        {
            var linesOne = txtInput.Lines;
            var linesTwo = txtInputTwo.Lines;

            Console.WriteLine(linesOne.Length);

            foreach (var (first, second) in linesOne.Zip(linesTwo, (f, s) => (f, s)))
            {
                var partsOne = first.Split('\t');
                var partsTwo = second.Split('|');


                if (partsOne.Length != 9 || partsTwo.Length != 2) continue;
                if (partsTwo[1].Contains(partsOne[1]))
                {
                    _data.Add(new ZData()
                    {
                        UID = partsOne[1],
                        FbPassword = partsOne[2],
                        Mail = partsOne[3],
                        MailPassword = partsOne[4],
                        FirstName = partsOne[5],
                        LastName = partsOne[6],
                        DateOfBirth = partsOne[7],
                        TwoFASecretKey = partsOne[8],
                        Token = partsTwo[0],
                        Cookie = partsTwo[1]
                    });
                }
                else
                {
                    MessageBox.Show(
                        @"There are mismatched rows in the two separate data sets. Make sure you have copied both sets of data correctly and that the row numbers match.",
                        @"Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            MessageBox.Show($@"{linesOne.Length} accounts have been processed successfully.");
        }

        private void btnMergeAndSave_Click(object sender, EventArgs e)
        {
            ProcessData();
            var lines = new List<string>();

            foreach (var d in _data)
            {
                lines.Add(
                    $@"{d.UID}|{d.FbPassword}|{d.Mail}|{d.MailPassword}|{d.FirstName}|{d.LastName}|{d.DateOfBirth}|{d.Token}|{d.TwoFASecretKey}|{d.Cookie}");
                Console.WriteLine(
                    $@"{d.UID}|{d.FbPassword}|{d.Mail}|{d.MailPassword}|{d.FirstName}|{d.LastName}|{d.DateOfBirth}|{d.Token}|{d.TwoFASecretKey}|{d.Cookie}");
            }

            var sfd = new SaveFileDialog();
            sfd.Filter = @"Txt File |*.txt";
            sfd.Title = @"Save Accounts List";
            sfd.FileName = $@"{lines.Count}_accounts.txt";

            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                File.WriteAllLines(sfd.FileName, lines);

                MessageBox.Show(@"The file has been successfully saved!", @"Info", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"Error: " + ex.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
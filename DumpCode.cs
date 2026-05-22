using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using CSFEnrollmentSystem.Forms;

namespace CSFEnrollmentSystem
{
    public static class DumpCode
    {
        public static void Run()
        {
            var user = new CSFEnrollmentSystem.Models.User { FullName = "Test User", Role = "Student" };
            var main = new MainForm(user);
            main.Show();

            DumpForm(new ApplicationForm(main), "ApplicationForm_Dump.txt");
            DumpForm(new TestingForm(main), "TestingForm_Dump.txt");
            DumpForm(new RequirementsForm(main), "RequirementsForm_Dump.txt");
            DumpForm(new PaymentForm(main), "PaymentForm_Dump.txt");
            DumpForm(new UniformForm(main), "UniformForm_Dump.txt");
            
            Application.Exit();
        }

        private static void DumpForm(Form f, string filename)
        {
            f.Show();
            var sb = new StringBuilder();
            
            Action<Control, string> dumpControl = null;
            dumpControl = (c, prefix) =>
            {
                if (c.Name != "")
                {
                    sb.AppendLine($"// {c.Name}");
                    sb.AppendLine($"this.{c.Name}.Location = new System.Drawing.Point({c.Left}, {c.Top});");
                    sb.AppendLine($"this.{c.Name}.Size = new System.Drawing.Size({c.Width}, {c.Height});");
                    
                    if (c is Label || c is TextBox || c is ComboBox || c is DateTimePicker || c is CheckBox)
                    {
                        sb.AppendLine($"this.{c.Name}.Font = new System.Drawing.Font(\"{c.Font.Name}\", {c.Font.Size}f, {(c.Font.Bold ? "System.Drawing.FontStyle.Bold" : "System.Drawing.FontStyle.Regular")});");
                        sb.AppendLine($"this.{c.Name}.ForeColor = System.Drawing.Color.FromArgb({c.ForeColor.A}, {c.ForeColor.R}, {c.ForeColor.G}, {c.ForeColor.B});");
                        sb.AppendLine($"this.{c.Name}.BackColor = System.Drawing.Color.FromArgb({c.BackColor.A}, {c.BackColor.R}, {c.BackColor.G}, {c.BackColor.B});");
                        
                        if (c is TextBox tb)
                            sb.AppendLine($"this.{tb.Name}.BorderStyle = System.Windows.Forms.BorderStyle.{tb.BorderStyle};");
                    }
                }
                foreach (Control child in c.Controls)
                {
                    dumpControl(child, prefix);
                }
            };
            
            dumpControl(f, "");
            File.WriteAllText(filename, sb.ToString());
            f.Close();
        }
    }
}

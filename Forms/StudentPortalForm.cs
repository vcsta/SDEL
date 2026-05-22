using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.Forms
{
    public class StudentPortalForm : PortalFormBase
    {
        private TextBox _lastName, _firstName, _middleName, _lrn, _previousSchool, _lastYearLevel;
        private TextBox _guardian, _contact, _email, _address;
        private ComboBox _gender, _gradeLevel, _strand, _studentType, _registrationSection;
        private DateTimePicker _dob;
        private Label _applicationResult;

        private TextBox _registrationKey, _registrationGradeLevel, _registrationStrand;
        private Label _registrationDetails;
        private Button _submitRegistration;
        private int? _loadedEnrollmentId;
        private string _loadedStatus;

        public StudentPortalForm()
        {
            BuildBase("Student Information Portal", "Student window: application form and registration form");
            Build();
        }

        private void Build()
        {
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = Palette.FontBase
            };
            Content.Controls.Add(tabs);

            var appPage = new TabPage("Application Form") { BackColor = Palette.Background };
            var regPage = new TabPage("Registration Form") { BackColor = Palette.Background };
            tabs.TabPages.Add(appPage);
            tabs.TabPages.Add(regPage);

            BuildApplicationPage(appPage);
            BuildRegistrationPage(regPage);
        }

        private void BuildApplicationPage(Control page)
        {
            var card = MakeCard("Application Form");
            card.Dock = DockStyle.Fill;
            page.Controls.Add(card);

            int x1 = 28, x2 = 310, x3 = 592;
            int y = 64, w = 240;

            FieldLabel(card, "Last Name *", x1, y); FieldLabel(card, "First Name *", x2, y); FieldLabel(card, "Middle Name", x3, y);
            _lastName = TextBox(card, "Dela Cruz", x1, y + 20, w);
            _firstName = TextBox(card, "Juan", x2, y + 20, w);
            _middleName = TextBox(card, "Santos", x3, y + 20, w);

            y += 62;
            FieldLabel(card, "Date of Birth *", x1, y); FieldLabel(card, "Gender *", x2, y); FieldLabel(card, "LRN", x3, y);
            _dob = UIHelper.MakeDatePicker(); _dob.SetBounds(x1, y + 20, w, 28); card.Controls.Add(_dob);
            _gender = Combo(card, new[] { "- Select -", "Male", "Female", "Other" }, x2, y + 20, w);
            _lrn = TextBox(card, "12-digit LRN", x3, y + 20, w);

            y += 62;
            FieldLabel(card, "Grade Level Applying *", x1, y); FieldLabel(card, "Strand / Track", x2, y); FieldLabel(card, "Student Type *", x3, y);
            _gradeLevel = Combo(card, new[]
            {
                "- Select -", "Kindergarten", "Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5", "Grade 6",
                "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11 (SHS)", "Grade 12 (SHS)"
            }, x1, y + 20, w);
            _strand = Combo(card, new[] { "- N/A -", "ABM", "HUMSS", "STEM", "TVL" }, x2, y + 20, w);
            _studentType = Combo(card, new[] { "New Student", "Old Student", "Transferee" }, x3, y + 20, w);

            y += 62;
            FieldLabel(card, "Previous School", x1, y); FieldLabel(card, "Last Grade Completed", x2, y);
            _previousSchool = TextBox(card, "Name of previous school", x1, y + 20, w);
            _lastYearLevel = TextBox(card, "e.g. Grade 6", x2, y + 20, w);

            y += 62;
            FieldLabel(card, "Parent / Guardian Name *", x1, y); FieldLabel(card, "Contact Number *", x2, y); FieldLabel(card, "Email", x3, y);
            _guardian = TextBox(card, "Full name", x1, y + 20, w);
            _contact = TextBox(card, "09XX-XXX-XXXX", x2, y + 20, w);
            _email = TextBox(card, "email@example.com", x3, y + 20, w);

            y += 62;
            FieldLabel(card, "Home Address *", x1, y);
            _address = TextBox(card, "Street, Barangay, City/Municipality, Province", x1, y + 20, 804);

            var submit = UIHelper.MakePrimaryBtn("Submit Application", 180);
            submit.SetBounds(x1, y + 66, 180, 36);
            submit.Click += SubmitApplication;
            card.Controls.Add(submit);

            _applicationResult = new Label
            {
                Text = "After submitting, take the entrance exam physically. The registrar will unlock registration after the result and requirements are cleared.",
                Font = Palette.FontSmall,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _applicationResult.SetBounds(x1 + 200, y + 66, 700, 44);
            card.Controls.Add(_applicationResult);

            card.Resize += (s, e) =>
            {
                int pad = 40;
                int gap = 30;
                int cw = (card.Width - (pad * 2) - (gap * 2)) / 3;
                if (cw < 240) cw = 240;
                int cx1 = pad;
                int cx2 = pad + cw + gap;
                int cx3 = pad + (cw + gap) * 2;

                if (_lastName != null) _lastName.SetBounds(cx1, _lastName.Top, cw, _lastName.Height);
                if (_firstName != null) _firstName.SetBounds(cx2, _firstName.Top, cw, _firstName.Height);
                if (_middleName != null) _middleName.SetBounds(cx3, _middleName.Top, cw, _middleName.Height);
                if (_dob != null) _dob.SetBounds(cx1, _dob.Top, cw, _dob.Height);
                if (_gender != null) _gender.SetBounds(cx2, _gender.Top, cw, _gender.Height);
                if (_lrn != null) _lrn.SetBounds(cx3, _lrn.Top, cw, _lrn.Height);
                if (_gradeLevel != null) _gradeLevel.SetBounds(cx1, _gradeLevel.Top, cw, _gradeLevel.Height);
                if (_strand != null) _strand.SetBounds(cx2, _strand.Top, cw, _strand.Height);
                if (_studentType != null) _studentType.SetBounds(cx3, _studentType.Top, cw, _studentType.Height);
                if (_previousSchool != null) _previousSchool.SetBounds(cx1, _previousSchool.Top, cw, _previousSchool.Height);
                if (_lastYearLevel != null) _lastYearLevel.SetBounds(cx2, _lastYearLevel.Top, cw, _lastYearLevel.Height);
                if (_guardian != null) _guardian.SetBounds(cx1, _guardian.Top, cw, _guardian.Height);
                if (_contact != null) _contact.SetBounds(cx2, _contact.Top, cw, _contact.Height);
                if (_email != null) _email.SetBounds(cx3, _email.Top, cw, _email.Height);
                if (_address != null) _address.SetBounds(cx1, _address.Top, (cx3 + cw) - cx1, _address.Height);
                if (submit != null) submit.Left = cx1;
                if (_applicationResult != null) _applicationResult.SetBounds(cx1 + 200, _applicationResult.Top, card.Width - cx1 - 240, _applicationResult.Height);

                foreach (Control c in card.Controls)
                {
                    if (c is Label lbl && c.Top > 40 && c != _applicationResult)
                    {
                        foreach (Control input in card.Controls)
                        {
                            if (input.Top == c.Top + 20)
                            {
                                c.Left = input.Left;
                                c.Width = input.Width;
                                break;
                            }
                        }
                    }
                }
            };
        }

        private void BuildRegistrationPage(Control page)
        {
            var card = MakeCard("Registration Form");
            card.Dock = DockStyle.Fill;
            page.Controls.Add(card);

            FieldLabel(card, "Enrollment ID / Student ID / LRN", 28, 64);
            _registrationKey = TextBox(card, "Enter your reference number", 28, 86, 260);

            var load = UIHelper.MakeOutlineBtn("Find Application", 150);
            load.SetBounds(300, 84, 150, 32);
            load.Click += LoadRegistration;
            card.Controls.Add(load);

            _registrationDetails = new Label
            {
                Text = "Registration is available after physical exam passing and registrar requirement verification.",
                Font = Palette.FontBase,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            _registrationDetails.SetBounds(28, 130, 820, 140);
            card.Controls.Add(_registrationDetails);

            FieldLabel(card, "Grade Level Applied", 28, 292);
            _registrationGradeLevel = TextBox(card, "", 28, 314, 200, true);

            FieldLabel(card, "Strand / Track", 248, 292);
            _registrationStrand = TextBox(card, "", 248, 314, 200, true);

            FieldLabel(card, "Section / Class Assignment", 468, 292);
            _registrationSection = Combo(card, new[] { "- Select -", "Section A", "Section B", "Section C", "Section D", "Section E" }, 468, 314, 260);

            _submitRegistration = UIHelper.MakePrimaryBtn("Submit Registration", 180);
            _submitRegistration.SetBounds(28, 362, 180, 36);
            _submitRegistration.Enabled = false;
            _submitRegistration.Click += SubmitRegistration;
            card.Controls.Add(_submitRegistration);

            card.Resize += (s, e) =>
            {
                int pad = 40;
                int gap = 30;
                int cw = (card.Width - (pad * 2) - (gap * 2)) / 3;
                if (cw < 200) cw = 200;
                int cx1 = pad;
                int cx2 = pad + cw + gap;
                int cx3 = pad + (cw + gap) * 2;

                if (_registrationKey != null) _registrationKey.SetBounds(cx1, _registrationKey.Top, cw * 2 + gap, _registrationKey.Height);
                if (load != null) load.Left = cx1 + cw * 2 + gap + 20;
                if (_registrationDetails != null) _registrationDetails.SetBounds(cx1, _registrationDetails.Top, card.Width - pad * 2, _registrationDetails.Height);
                if (_registrationGradeLevel != null) _registrationGradeLevel.SetBounds(cx1, _registrationGradeLevel.Top, cw, _registrationGradeLevel.Height);
                if (_registrationStrand != null) _registrationStrand.SetBounds(cx2, _registrationStrand.Top, cw, _registrationStrand.Height);
                if (_registrationSection != null) _registrationSection.SetBounds(cx3, _registrationSection.Top, cw, _registrationSection.Height);
                if (_submitRegistration != null) _submitRegistration.Left = cx1;

                foreach (Control c in card.Controls)
                {
                    if (c is Label lbl && c.Top > 40 && c != _registrationDetails)
                    {
                        foreach (Control input in card.Controls)
                        {
                            if (input.Top == c.Top + 22)
                            {
                                c.Left = input.Left;
                                c.Width = input.Width;
                                break;
                            }
                        }
                    }
                }
            };
        }

        private void SubmitApplication(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UIHelper.GetText(_lastName)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_firstName)) ||
                _gender.SelectedIndex < 1 ||
                _gradeLevel.SelectedIndex < 1 ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_guardian)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_contact)) ||
                string.IsNullOrWhiteSpace(UIHelper.GetText(_address)))
            {
                MessageBox.Show("Please fill in all required fields.", "Application", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var student = new Student
                {
                    LastName = UIHelper.GetText(_lastName),
                    FirstName = UIHelper.GetText(_firstName),
                    MiddleName = UIHelper.GetText(_middleName),
                    DateOfBirth = _dob.Value,
                    Gender = _gender.SelectedItem.ToString(),
                    LRN = UIHelper.GetText(_lrn),
                    StudentType = _studentType.SelectedItem.ToString(),
                    PreviousSchool = UIHelper.GetText(_previousSchool),
                    LastYearLevel = UIHelper.GetText(_lastYearLevel),
                    GuardianName = UIHelper.GetText(_guardian),
                    ContactNumber = UIHelper.GetText(_contact),
                    EmailAddress = UIHelper.GetText(_email),
                    HomeAddress = UIHelper.GetText(_address)
                };

                int studentId = StudentDAL.InsertStudent(student);
                int enrollmentId = EnrollmentDAL.CreateEnrollment(new Enrollment
                {
                    StudentId = studentId,
                    SyId = 1,
                    GradeLevel = _gradeLevel.SelectedItem.ToString(),
                    Strand = _strand.SelectedIndex > 0 ? _strand.SelectedItem.ToString() : null,
                    EnrollmentType = student.StudentType
                });

                EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, 2, "For Testing");
                _applicationResult.Text = "Submitted. Student ID: " + studentId + " | Enrollment ID: " + enrollmentId +
                    ". Please take the entrance exam physically, then proceed to the registrar after passing.";
                MessageBox.Show(_applicationResult.Text, "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving application: " + ex.Message, "Application", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRegistration(object sender, EventArgs e)
        {
            DataRow row = PortalWorkflowDAL.GetApplicationByKey(UIHelper.GetText(_registrationKey));
            if (row == null)
            {
                _loadedEnrollmentId = null;
                _loadedStatus = null;
                _submitRegistration.Enabled = false;
                _registrationDetails.Text = "No application found for that reference number.";
                return;
            }

            _loadedEnrollmentId = Convert.ToInt32(row["enrollment_id"]);
            _loadedStatus = row["status"].ToString();

            string status = _loadedStatus;
            bool canRegister = status == "For Payment" || status == "Enrolled";
            _submitRegistration.Enabled = canRegister && status != "Enrolled";
            _registrationGradeLevel.Text = row["grade_level"] == DBNull.Value ? "" : row["grade_level"].ToString();
            _registrationGradeLevel.ForeColor = Palette.TextPrimary;
            _registrationStrand.Text = row["strand"] == DBNull.Value ? "N/A" : row["strand"].ToString();
            _registrationStrand.ForeColor = Palette.TextPrimary;

            string loadedSection = row["section"] == DBNull.Value ? "" : row["section"].ToString();
            if (_registrationSection.Items.Contains(loadedSection))
                _registrationSection.SelectedItem = loadedSection;
            else if (!string.IsNullOrEmpty(loadedSection))
            {
                _registrationSection.Items.Add(loadedSection);
                _registrationSection.SelectedItem = loadedSection;
            }
            else
                _registrationSection.SelectedIndex = 0;
            _registrationSection.ForeColor = Palette.TextPrimary;

            _registrationDetails.Text =
                "Student: " + row["last_name"] + ", " + row["first_name"] + Environment.NewLine +
                "Grade Level: " + row["grade_level"] + "    Strand: " + (row["strand"] == DBNull.Value ? "" : row["strand"]) + Environment.NewLine +
                "Status: " + status + Environment.NewLine + Environment.NewLine +
                (canRegister
                    ? "Registration is unlocked. Fill in the section, submit registration, then pay to the cashier physically."
                    : "Registration is locked. The physical exam must be passed and requirements must be verified by the registrar first.");
        }

        private void SubmitRegistration(object sender, EventArgs e)
        {
            if (!_loadedEnrollmentId.HasValue)
                return;

            try
            {
                string section = _registrationSection.SelectedItem?.ToString();
                if (section == "- Select -") section = "";
                
                PortalWorkflowDAL.SaveRegistration(_loadedEnrollmentId.Value, section);
                MessageBox.Show("Registration submitted. Please pay to the cashier physically, then proceed to Admin for Stage 5 enrollment.",
                    "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegistration(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving registration: " + ex.Message, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

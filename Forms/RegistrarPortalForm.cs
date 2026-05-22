using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public class RegistrarPortalForm : PortalFormBase
    {
        private TextBox _search;
        private ComboBox _status;
        private DataGridView _grid;
        private Label _details;
        private TextBox _registrar;
        private CheckedListBox _requirements;
        private Label _requirementNote;
        private int? _selectedEnrollmentId;

        public RegistrarPortalForm()
        {
            BuildBase("Registrar Portal", "Find submitted application forms, record physical exam result, and verify requirements");
            Build();
            LoadApplications();
        }

        private void Build()
        {
            var top = MakeCard("Application Search");
            top.Dock = DockStyle.Top;
            top.Height = 120;
            Content.Controls.Add(top);

            FieldLabel(top, "Search", 22, 52);
            _search = TextBox(top, "Enrollment ID, Student ID, LRN, or name", 22, 74, 280);

            FieldLabel(top, "Status", 318, 52);
            _status = Combo(top, new[] { "All", "For Testing", "For Requirements", "For Payment", "Enrolled", "Rejected" }, 318, 74, 160);

            var find = UIHelper.MakePrimaryBtn("Search", 100);
            find.SetBounds(492, 72, 100, 32);
            find.Click += (s, e) => LoadApplications();
            top.Controls.Add(find);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 680,
                BackColor = Palette.Background
            };
            Content.Controls.Add(split);
            split.BringToFront();

            var gridCard = MakeCard("Applications");
            gridCard.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(gridCard);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Palette.Surface,
                BorderStyle = BorderStyle.None
            };
            _grid.SelectionChanged += GridSelectionChanged;
            gridCard.Controls.Add(_grid);
            _grid.BringToFront();

            var actionCard = MakeCard("Registrar Actions");
            actionCard.Dock = DockStyle.Fill;
            actionCard.AutoScroll = true;
            split.Panel2.Controls.Add(actionCard);

            _details = new Label
            {
                Text = "Select an application.",
                Font = Palette.FontBase,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            _details.SetBounds(20, 50, 360, 100);
            actionCard.Controls.Add(_details);

            FieldLabel(actionCard, "Registrar Name", 20, 156);
            _registrar = TextBox(actionCard, "Registrar on duty", 20, 176, 240);

            var pass = UIHelper.MakeSuccessBtn("Mark Physical Exam Passed", 230);
            pass.SetBounds(20, 214, 230, 32);
            pass.Click += (s, e) => MarkExam(true);
            actionCard.Controls.Add(pass);

            var fail = UIHelper.MakeButton("Mark Exam Failed", Palette.Danger, Color.White);
            fail.SetBounds(20, 252, 230, 32);
            fail.Click += (s, e) => MarkExam(false);
            actionCard.Controls.Add(fail);

            var reqTitle = new Label
            {
                Text = "Requirements Checklist",
                Font = Palette.FontBold,
                ForeColor = Palette.TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            reqTitle.SetBounds(20, 296, 260, 20);
            actionCard.Controls.Add(reqTitle);

            _requirements = new CheckedListBox
            {
                CheckOnClick = true,
                Font = Palette.FontSmall,
                BackColor = Palette.Surface,
                ForeColor = Palette.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle
            };
            _requirements.SetBounds(20, 320, 340, 130);
            actionCard.Controls.Add(_requirements);

            _requirementNote = new Label
            {
                Text = "Note: For old students, submit Letter A only.",
                Font = Palette.FontTiny,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            _requirementNote.SetBounds(20, 456, 340, 24);
            actionCard.Controls.Add(_requirementNote);

            var verify = UIHelper.MakeSuccessBtn("Confirm Requirements", 230);
            verify.SetBounds(20, 484, 230, 36);
            verify.Click += VerifyRequirements;
            actionCard.Controls.Add(verify);
        }

        private void LoadApplications()
        {
            try
            {
                _grid.DataSource = PortalWorkflowDAL.SearchApplications(UIHelper.GetText(_search), _status.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load applications: " + ex.Message, "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridSelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.DataBoundItem == null) return;
            var view = _grid.CurrentRow.DataBoundItem as DataRowView;
            if (view == null) return;

            _selectedEnrollmentId = Convert.ToInt32(view["Enrollment ID"]);
            _details.Text =
                "Enrollment ID: " + view["Enrollment ID"] + Environment.NewLine +
                "Student: " + view["Student Name"] + Environment.NewLine +
                "Grade: " + view["Grade Level"] + Environment.NewLine +
                "Status: " + view["Status"] + Environment.NewLine +
                "Type: " + view["Student Type"] + Environment.NewLine +
                "Contact: " + view["Contact No."];

            LoadRequirementChecklist();
        }

        private void MarkExam(bool passed)
        {
            if (!_selectedEnrollmentId.HasValue)
            {
                MessageBox.Show("Select an application first.", "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PortalWorkflowDAL.MarkPhysicalExamResult(_selectedEnrollmentId.Value, passed);
            LoadApplications();
        }

        private void VerifyRequirements(object sender, EventArgs e)
        {
            if (!_selectedEnrollmentId.HasValue)
            {
                MessageBox.Show("Select an application first.", "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(UIHelper.GetText(_registrar)))
            {
                MessageBox.Show("Enter the registrar name.", "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var checkedIds = new List<int>();
            foreach (object item in _requirements.CheckedItems)
            {
                var req = item as RequirementChecklistItem;
                if (req != null) checkedIds.Add(req.ReqTypeId);
            }

            bool complete = PortalWorkflowDAL.VerifyRequirements(_selectedEnrollmentId.Value, UIHelper.GetText(_registrar), checkedIds);
            if (complete)
            {
                MessageBox.Show("Requirements verified. The student can now complete registration, pay physically to the cashier, then proceed to Admin.",
                    "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Checklist saved, but not all required documents are checked yet.",
                    "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LoadRequirementChecklist();
            LoadApplications();
        }

        private void LoadRequirementChecklist()
        {
            _requirements.Items.Clear();
            if (!_selectedEnrollmentId.HasValue) return;

            try
            {
                DataTable table = PortalWorkflowDAL.GetRequirementChecklist(_selectedEnrollmentId.Value);
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    DataRow row = table.Rows[i];
                    string code = row["req_code"].ToString().Trim();
                    string name = row["req_name"].ToString();
                    string desc = row["req_description"].ToString();
                    bool required = Convert.ToBoolean(row["is_required"]);
                    bool submitted = Convert.ToBoolean(row["is_submitted"]);
                    string studentType = row["enrollment_type"].ToString();
                    bool oldStudentRequired = studentType == "Old Student" && code == "A";
                    bool oldStudentOptional = studentType == "Old Student" && code != "A";

                    string marker = oldStudentRequired || (!oldStudentOptional && required) ? "Required" : "If applicable";
                    var item = new RequirementChecklistItem(
                        Convert.ToInt32(row["req_type_id"]),
                        code + ". " + name + (string.IsNullOrWhiteSpace(desc) ? "" : " - " + desc) + " (" + marker + ")");

                    int index = _requirements.Items.Add(item);
                    _requirements.SetItemChecked(index, submitted);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load requirement checklist: " + ex.Message, "Registrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class RequirementChecklistItem
        {
            public int ReqTypeId { get; private set; }
            private readonly string _text;

            public RequirementChecklistItem(int reqTypeId, string text)
            {
                ReqTypeId = reqTypeId;
                _text = text;
            }

            public override string ToString()
            {
                return _text;
            }
        }
    }
}

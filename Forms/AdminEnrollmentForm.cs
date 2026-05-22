using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CSFEnrollmentSystem.DAL;
using CSFEnrollmentSystem.Helpers;

namespace CSFEnrollmentSystem.Forms
{
    public class AdminEnrollmentForm : PortalFormBase
    {
        private TextBox _search;
        private DataGridView _grid;
        private Label _details;
        private TextBox _section;
        private int? _selectedEnrollmentId;

        public AdminEnrollmentForm()
        {
            BuildBase("Admin Enrollment", "Stage 5: finalize enrollment after physical cashier payment");
            Build();
            LoadReadyForEnrollment();
        }

        private void Build()
        {
            var top = MakeCard("Students Ready for Stage 5");
            top.Dock = DockStyle.Top;
            top.Height = 100;
            Content.Controls.Add(top);

            FieldLabel(top, "Search", 22, 52);
            _search = TextBox(top, "Enrollment ID, Student ID, LRN, or name", 22, 74, 280);

            var find = UIHelper.MakePrimaryBtn("Search", 100);
            find.SetBounds(316, 72, 100, 32);
            find.Click += (s, e) => LoadReadyForEnrollment();
            top.Controls.Add(find);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 720,
                BackColor = Palette.Background
            };
            Content.Controls.Add(split);
            split.BringToFront();

            var gridCard = MakeCard("For Admin Finalization");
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

            var actionCard = MakeCard("Stage 5 Enrollment");
            actionCard.Dock = DockStyle.Fill;
            split.Panel2.Controls.Add(actionCard);

            _details = new Label
            {
                Text = "Select a student.",
                Font = Palette.FontBase,
                ForeColor = Palette.TextMuted,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            _details.SetBounds(20, 52, 360, 160);
            actionCard.Controls.Add(_details);

            FieldLabel(actionCard, "Final Section", 20, 236);
            _section = TextBox(actionCard, "e.g. 7 - San Francisco", 20, 258, 240);

            var finalize = UIHelper.MakeSuccessBtn("Finalize as Enrolled", 220);
            finalize.SetBounds(20, 314, 220, 38);
            finalize.Click += FinalizeEnrollment;
            actionCard.Controls.Add(finalize);
        }

        private void LoadReadyForEnrollment()
        {
            try
            {
                _grid.DataSource = PortalWorkflowDAL.SearchApplications(UIHelper.GetText(_search), "For Payment");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load students: " + ex.Message, "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridSelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.DataBoundItem == null) return;
            var view = _grid.CurrentRow.DataBoundItem as DataRowView;
            if (view == null) return;

            _selectedEnrollmentId = Convert.ToInt32(view["Enrollment ID"]);
            _section.Text = view["Section"].ToString();
            _section.ForeColor = Palette.TextPrimary;
            _details.Text =
                "Enrollment ID: " + view["Enrollment ID"] + Environment.NewLine +
                "Student: " + view["Student Name"] + Environment.NewLine +
                "Grade: " + view["Grade Level"] + Environment.NewLine +
                "Status: " + view["Status"] + Environment.NewLine + Environment.NewLine +
                "Confirm cashier payment physically before finalizing.";
        }

        private void FinalizeEnrollment(object sender, EventArgs e)
        {
            if (!_selectedEnrollmentId.HasValue)
            {
                MessageBox.Show("Select a student first.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PortalWorkflowDAL.FinalizeEnrollment(_selectedEnrollmentId.Value, UIHelper.GetText(_section));
            MessageBox.Show("Student is now officially enrolled.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadReadyForEnrollment();
        }
    }
}

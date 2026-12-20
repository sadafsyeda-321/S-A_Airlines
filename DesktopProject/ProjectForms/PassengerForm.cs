using DesktopProject.Model;
using DesktopProject.ServiceLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesktopProject.ProjectForms
{
    public partial class PassengerForm : Form
    {
        public PassengerForm()
        {
            InitializeComponent();
            BuildUi();

            bookTicketToolStripMenuItem.Click += (s, e) => ShowBookMode();
            cancelToolStripMenuItem.Click += (s, e) => ShowCancelMode();
        }
        private readonly TicketService _ticketService = new TicketService();
        private readonly FlightService _flightService = new FlightService();

        // controls created in code (the menu strip comes from the Designer)
        private Panel pnlBook = null!;
        private Panel pnlCancel = null!;
        private DataGridView gridTickets = null!;

        // Book panel
        private TextBox txtBookCnic = null!;
        private ComboBox cmbFlight = null!;
        private ComboBox cmbSeatClass = null!;
        private Button btnBook = null!;
        // Cancel panel
        private TextBox txtCancelTicketNum = null!;
        private TextBox txtCancelCnic = null!;
        private Button btnFind = null!;
        private Button btnDelete = null!;
        private Tickets? _foundTicket;
        private void BuildUi()
        {
            // ---- shared table ----
            gridTickets = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            gridTickets.Columns.Add("TicketNum", "Ticket No");
            gridTickets.Columns.Add("FlightNum", "Flight");
            gridTickets.Columns.Add("CNIC", "CNIC");
            gridTickets.Columns.Add("SeatClass", "Seat Class");
            gridTickets.Columns.Add("Price", "Price");
            // ---- Book panel ----
            pnlBook = new Panel { Dock = DockStyle.Top, Height = 90, Visible = false };
            txtBookCnic = new TextBox { Location = new Point(90, 15), Width = 160 };
            cmbFlight = new ComboBox { Location = new Point(330, 15), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSeatClass = new ComboBox { Location = new Point(540, 15), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSeatClass.Items.AddRange(new object[] { "Premium", "Business", "Executive", "Economy" });
            cmbSeatClass.SelectedIndex = 3;
            btnBook = new Button { Text = "Book", Location = new Point(90, 50), Width = 100 };
            btnBook.Click += btnBook_Click;
            pnlBook.Controls.AddRange(new Control[]
            {
                new Label { Text = "CNIC:",  Location = new Point(10, 18),  AutoSize = true },
                txtBookCnic,
                new Label { Text = "Flight:", Location = new Point(280, 18), AutoSize = true },
                cmbFlight,
                new Label { Text = "Class:",  Location = new Point(490, 18), AutoSize = true },
                cmbSeatClass,
                btnBook
            });
            // ---- Cancel panel ----
            pnlCancel = new Panel { Dock = DockStyle.Top, Height = 90, Visible = false };
            txtCancelTicketNum = new TextBox { Location = new Point(90, 15), Width = 160 };
            txtCancelCnic = new TextBox { Location = new Point(330, 15), Width = 160 };
            btnFind = new Button { Text = "Find", Location = new Point(90, 50), Width = 100 };
            btnDelete = new Button { Text = "Delete", Location = new Point(200, 50), Width = 100, Enabled = false };
            btnFind.Click += btnFind_Click;
            btnDelete.Click += btnDelete_Click;
            pnlCancel.Controls.AddRange(new Control[]
            {
                new Label { Text = "Ticket No:", Location = new Point(10, 18),  AutoSize = true },
                txtCancelTicketNum,
                new Label { Text = "CNIC:",      Location = new Point(280, 18), AutoSize = true },
                txtCancelCnic,
                btnFind,
                btnDelete
            });
            // Order matters for docking: Fill first, then Top panels, menu strip last
            Controls.Add(gridTickets);
            Controls.Add(pnlBook);
            Controls.Add(pnlCancel);
            menuStrip1.BringToFront();
        }
        // ---------------------------------------------------------------
        //  Mode switching
        // ---------------------------------------------------------------
        private void ShowBookMode()
        {
            pnlCancel.Visible = false;
            pnlBook.Visible = true;
            gridTickets.Rows.Clear();

            // fill the flight list
            cmbFlight.Items.Clear();
            foreach (Flight f in _flightService.GetAllFlights())
            {
                cmbFlight.Items.Add(f.FlightNum);
            }
            if (cmbFlight.Items.Count > 0) cmbFlight.SelectedIndex = 0;
        }
        private void ShowCancelMode()
        {
            pnlBook.Visible = false;
            pnlCancel.Visible = true;
            gridTickets.Rows.Clear();
            txtCancelTicketNum.Clear();
            txtCancelCnic.Clear();
            btnDelete.Enabled = false;
            _foundTicket = null;
        }
        //  BOOK
        private void btnBook_Click(object? sender, EventArgs e)
        {
            string cnic = txtBookCnic.Text.Trim();
            if (cnic == "" || cmbFlight.SelectedItem == null || cmbSeatClass.SelectedItem == null)
            {
                MessageBox.Show("Please enter CNIC and choose a flight and seat class.");
                return;
            }
            string result = _ticketService.BookTicket(
                cnic, cmbFlight.SelectedItem.ToString()!, cmbSeatClass.SelectedItem.ToString()!);
            MessageBox.Show(result);
            // show this passenger's booked tickets in the table
            LoadGrid(_ticketService.GetTicketsByCnic(cnic));
        }
        //  CANCEL   + CNIC)
        private void btnFind_Click(object? sender, EventArgs e)
        {
            gridTickets.Rows.Clear();
            btnDelete.Enabled = false;
            _foundTicket = null;

            string ticketNum = txtCancelTicketNum.Text.Trim();
            string cnic = txtCancelCnic.Text.Trim();
            if (ticketNum == "" || cnic == "")
            {
                MessageBox.Show("Enter both Ticket No and CNIC.");
                return;
            }

            foreach (Tickets t in _ticketService.GetTicketsByCnic(cnic))
            {
                if (t.TicketNum.ToString() == ticketNum)
                {
                    _foundTicket = t;
                    break;
                }
            }
            if (_foundTicket == null)
            {
                MessageBox.Show("No ticket found with that Ticket No and CNIC.");
                return;
            }

            LoadGrid(new List<Tickets> { _foundTicket });
            btnDelete.Enabled = true;
        }
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_foundTicket == null) return;
            var confirm = MessageBox.Show(
                $"Cancel ticket {_foundTicket.TicketNum}?", "Confirm cancellation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            bool ok = _ticketService.CancelTicket(_foundTicket.TicketNum.ToString(), _foundTicket.CNIC);
            if (ok)
            {
                MessageBox.Show("Ticket cancelled successfully.");
                gridTickets.Rows.Clear();
                btnDelete.Enabled = false;
                _foundTicket = null;
                txtCancelTicketNum.Clear();
                txtCancelCnic.Clear();
            }
            else
            {
                MessageBox.Show("Cancellation failed.");
            }
        }
        private void LoadGrid(List<Tickets> tickets)
        {
            gridTickets.Rows.Clear();
            foreach (Tickets t in tickets)
            {
                gridTickets.Rows.Add(t.TicketNum, t.FlightNum, t.CNIC, t.SeatClass, t.Price);
            }
        }
    }
}

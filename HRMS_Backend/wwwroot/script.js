const API_URL = "/api/employee";

// 1. Fetch and Display Employees
async function loadEmployees() {
    try {
        const response = await fetch(API_URL);
        const employees = await response.json();
        renderTable(employees);
    } catch (error) {
        console.error("Error loading data:", error);
    }
}

function renderTable(data) {
    const tableBody = document.getElementById('employeeTableBody');
    tableBody.innerHTML = ''; // Clear old data

    data.forEach(emp => {
        const row = `
            <tr>
                <td>${emp.fullName}</td>
                <td>${emp.email}</td>
                <td>${emp.department}</td>
                <td>
                    <button class="btn-warning" onclick="editEmployee('${emp.id}')">Edit</button>
                    <button class="btn-danger" onclick="deleteEmployee('${emp.id}')">Delete</button>
                </td>
            </tr>
        `;
        tableBody.innerHTML += row;
    });
}

// 2. Add or Update Employee
async function saveEmployee() {
    const id = document.getElementById('employeeId').value;
    const employee = {
        fullName: document.getElementById('fullName').value,
        email: document.getElementById('email').value,
        department: document.getElementById('department').value
    };

    const method = id ? 'PUT' : 'POST'; // If ID exists, it's Update, else Create
    const url = id ? `${API_URL}/${id}` : API_URL;

    const response = await fetch(url, {
        method: method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(employee)
    });

    if (response.ok) {
        resetForm();
        loadEmployees(); // Refresh list
    } else {
        alert("Failed to save data!");
    }
}

// 3. Delete Employee
async function deleteEmployee(id) {
    if (confirm("Are you sure you want to delete this employee?")) {
        const response = await fetch(`${API_URL}/${id}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            loadEmployees();
        }
    }
}

// 4. Populate Form for Editing
async function editEmployee(id) {
    const response = await fetch(`${API_URL}/${id}`);
    const emp = await response.json();

    document.getElementById('employeeId').value = emp.id;
    document.getElementById('fullName').value = emp.fullName;
    document.getElementById('email').value = emp.email;
    document.getElementById('department').value = emp.department;

    // Change button text
    document.getElementById('saveBtn').innerText = "Update Employee";
}

// 5. Reset Form
function resetForm() {
    document.getElementById('employeeId').value = '';
    document.getElementById('fullName').value = '';
    document.getElementById('email').value = '';
    document.getElementById('department').value = '';
    document.getElementById('saveBtn').innerText = "Add Employee";
}

// Initialize
loadEmployees();
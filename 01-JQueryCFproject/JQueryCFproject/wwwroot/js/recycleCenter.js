$(document).ready(function () {
    ShowCenterData();
});

function ClearTextBox() {
    $('#CenterId').val('');
    $('#CenterName').val('');
    $('#Location').val('');
    $('#DailyCapacityKg').val('');
}

function HideModalPopUp() {
    $('#CenterModal').modal('hide');
}

// 1. LISTELEME
function ShowCenterData() {
    var url = $('#urlCenterData').val();
    $.ajax({
        url: url,
        type: 'GET',
        dataType: 'json',
        contentType: 'application/json;charset=utf-8;',
        success: function (result) {
            var object = '';
            $.each(result, function (index, item) {
                object += '<tr>';
                object += '<td>' + item.id + '</td>';
                object += '<td>' + item.centerName + '</td>';
                object += '<td>' + item.location + '</td>';
                object += '<td>' + item.dailyCapacityKg + ' kg</td>';
                object += '<td>' +
                    '<a href="#" class="btn btn-sm btn-primary me-1" onclick="Edit(' + item.id + ')">Edit</a>' +
                    '<a href="#" class="btn btn-sm btn-danger" onclick="Delete(' + item.id + ');">Delete</a>' +
                    '</td>';
                object += '</tr>';
            });
            $('#table_data').html(object);
        },
        error: function () {
            alert("Merkez verileri yüklenemedi.");
        }
    });
}

// Yeni Ekleme Modalı Açılışı
$('#btnAddCenter').click(function () {
    ClearTextBox();
    $('#CenterModal').modal('show');
    $('#divCenterId').hide();
    $('#AddCenter').css('display', 'block');
    $('#btnUpdate').css('display', 'none');
    $('#centerHeading').text('Add Recycle Center');
});

// 2. EKLEME
function AddCenter() {
    var url = $('#urlAddCenter').val();
    var objData = {
        CenterName: $('#CenterName').val(),
        Location: $('#Location').val(),
        DailyCapacityKg: parseFloat($('#DailyCapacityKg').val())
    };

    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Recycle center saved successfully!');
            ClearTextBox();
            ShowCenterData();
            HideModalPopUp();
        },
        error: function () {
            alert("Kayıt sırasında bir hata oluştu.");
        }
    });
}

// 3. DÜZENLEME MODALI DOLDURMA
function Edit(id) {
    var url = $('#urlCenterData').val().replace("CenterList", "Edit") + "?id=" + id;
    $.ajax({
        url: url,
        type: 'GET',
        dataType: 'json',
        success: function (result) {
            $('#CenterId').val(result.id);
            $('#CenterName').val(result.centerName);
            $('#Location').val(result.location);
            $('#DailyCapacityKg').val(result.dailyCapacityKg);

            $('#CenterModal').modal('show');
            $('#divCenterId').show();
            $('#AddCenter').css('display', 'none');
            $('#btnUpdate').css('display', 'block');
            $('#centerHeading').text('Update Recycle Center');
        },
        error: function () {
            alert("Merkez bilgisi getirilemedi.");
        }
    });
}

// 4. GÜNCELLEME
function UpdateCenter() {
    var objData = {
        Id: parseInt($('#CenterId').val()),
        CenterName: $('#CenterName').val(),
        Location: $('#Location').val(),
        DailyCapacityKg: parseFloat($('#DailyCapacityKg').val())
    };

    var url = $('#urlCenterData').val().replace("CenterList", "Update");
    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Center updated successfully!');
            HideModalPopUp();
            ShowCenterData();
        },
        error: function () {
            alert("Güncelleme başarısız.");
        }
    });
}

// 5. SİLME
function Delete(id) {
    if (confirm("Are you sure you want to delete this center?")) {
        var url = $('#urlCenterData').val().replace("CenterList", "Delete") + "?id=" + id;
        $.ajax({
            url: url,
            type: 'POST',
            success: function () {
                alert('Center deleted successfully!');
                ShowCenterData();
            },
            error: function () {
                alert("Silme işlemi başarısız.");
            }
        });
    }
}
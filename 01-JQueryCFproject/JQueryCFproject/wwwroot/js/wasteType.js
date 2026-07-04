$(document).ready(function () {
    ShowWasteTypeData();
});

function ClearTextBox() {
    $('#TypeId').val('');
    $('#TypeName').val('');
    $('#PointPerKg').val('');
}

function HideModalPopUp() {
    $('#WasteTypeModal').modal('hide');
}

// 1. LISTELEME
function ShowWasteTypeData() {
    var url = $('#urlWasteTypeData').val();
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
                object += '<td>' + item.name + '</td>';
                object += '<td>' + item.pointPerKg + ' Puan</td>';
                object += '<td>' +
                    '<a href="#" class="btn btn-sm btn-primary me-1" onclick="Edit(' + item.id + ')">Edit</a>' +
                    '<a href="#" class="btn btn-sm btn-danger" onclick="Delete(' + item.id + ');">Delete</a>' +
                    '</td>';
                object += '</tr>';
            });
            $('#table_data').html(object);
        },
        error: function () {
            alert("Atık türleri yüklenemedi.");
        }
    });
}

// Yeni Ekleme Modalı Açılışı
$('#btnAddWasteType').click(function () {
    ClearTextBox();
    $('#WasteTypeModal').modal('show');
    $('#divTypeId').hide();
    $('#AddWasteType').css('display', 'block');
    $('#btnUpdate').css('display', 'none');
    $('#wasteTypeHeading').text('Add Waste Type');
});

// 2. EKLEME
function AddWasteType() {
    var url = $('#urlAddWasteType').val();
    var objData = {
        Name: $('#TypeName').val(),
        PointPerKg: parseInt($('#PointPerKg').val())
    };

    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Waste type saved successfully!');
            ClearTextBox();
            ShowWasteTypeData();
            HideModalPopUp();
        },
        error: function () {
            alert("Kayıt sırasında bir hata oluştu.");
        }
    });
}

// 3. DÜZENLEME MODALI DOLDURMA
function Edit(id) {
    var url = $('#urlWasteTypeData').val().replace("WasteTypeList", "Edit") + "?id=" + id;
    $.ajax({
        url: url,
        type: 'GET',
        dataType: 'json',
        success: function (result) {
            $('#TypeId').val(result.id);
            $('#TypeName').val(result.name);
            $('#PointPerKg').val(result.pointPerKg);

            $('#WasteTypeModal').modal('show');
            $('#divTypeId').show();
            $('#AddWasteType').css('display', 'none');
            $('#btnUpdate').css('display', 'block');
            $('#wasteTypeHeading').text('Update Waste Type');
        },
        error: function () {
            alert("Atık bilgisi getirilemedi.");
        }
    });
}

// 4. GÜNCELLEME
function UpdateWasteType() {
    var objData = {
        Id: parseInt($('#TypeId').val()),
        Name: $('#TypeName').val(),
        PointPerKg: parseInt($('#PointPerKg').val())
    };

    var url = $('#urlWasteTypeData').val().replace("WasteTypeList", "Update");
    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Waste type updated successfully!');
            HideModalPopUp();
            ShowWasteTypeData();
        },
        error: function () {
            alert("Güncelleme başarısız.");
        }
    });
}

// 5. SİLME
function Delete(id) {
    if (confirm("Are you sure you want to delete this waste type?")) {
        var url = $('#urlWasteTypeData').val().replace("WasteTypeList", "Delete") + "?id=" + id;
        $.ajax({
            url: url,
            type: 'POST',
            success: function () {
                alert('Waste type deleted successfully!');
                ShowWasteTypeData();
            },
            error: function () {
                alert("Silme işlemi başarısız.");
            }
        });
    }
}
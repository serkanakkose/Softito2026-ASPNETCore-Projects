$(document).ready(function () {
    ShowDisposalData();
});

// Form temizleme fonksiyonu
function ClearTextBox() {
    $('#LogId').val('');
    $('#MemberName').val('');
    $('#WasteType').val('');
    $('#Weight').val('');
    $('#CenterName').val('');
}

// Modalı kapatma fonksiyonu
function HideModalPopUp() {
    $('#DisposalModal').modal('hide');
}

// 1. LISTELEME (GET)
function ShowDisposalData() {
    var url = $('#urlDisposalData').val();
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
                object += '<td>' + item.memberName + '</td>';
                object += '<td>' + item.wasteType + '</td>';
                object += '<td>' + item.weight + ' kg</td>';
                object += '<td>' + item.centerName + '</td>';
                object += '<td>' +
                    '<a href="#" class="btn btn-sm btn-primary me-1" onclick="Edit(' + item.id + ')">Edit</a>' +
                    '<a href="#" class="btn btn-sm btn-danger" onclick="Delete(' + item.id + ');">Delete</a>' +
                    '</td>';
                object += '</tr>';
            });
            $('#table_data').html(object);
        },
        error: function () {
            alert("Veriler yüklenemedi.");
        }
    });
}

// "Add Disposal Log" butonuna basıldığında modalı açar
$('#btnAddDisposal').click(function () {
    ClearTextBox();
    $('#DisposalModal').modal('show');
    $('#divLogId').hide();
    $('#AddDisposal').css('display', 'block');
    $('#btnUpdate').css('display', 'none');
    $('#disposalHeading').text('New Waste Disposal Log');
});

// 2. EKLEME (POST)
function AddDisposal() {
    var url = $('#urlAddDisposal').val();
    var objData = {
        MemberName: $('#MemberName').val(),
        WasteType: $('#WasteType').val(),
        Weight: parseFloat($('#Weight').val()),
        CenterName: $('#CenterName').val()
    };  

    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Disposal log saved successfully!');
            ClearTextBox();
            ShowDisposalData();
            HideModalPopUp();
        },
        error: function () {
            alert("Kayıt esnasında bir hata oluştu.");
        }
    });
}

// 3. DÜZENLEME MODALINI DOLDURMA (GET)
function Edit(id) {
    var url = $('#urlDisposalData').val().replace("DisposalList", "Edit") + "?id=" + id;
    $.ajax({
        url: url,
        type: 'GET',
        dataType: 'json',
        success: function (result) {
            $('#LogId').val(result.id);
            $('#MemberName').val(result.memberName);
            $('#WasteType').val(result.wasteType);
            $('#Weight').val(result.weight);
            $('#CenterName').val(result.centerName);

            $('#DisposalModal').modal('show');
            $('#divLogId').show();
            $('#AddDisposal').css('display', 'none');
            $('#btnUpdate').css('display', 'block');
            $('#disposalHeading').text('Update Waste Disposal Log');
        },
        error: function () {
            alert("Veri getirilirken bir hata oluştu.");
        }
    });
}

// 4. GÜNCELLEME (POST)
function UpdateDisposal() {
    var objData = {
        Id: parseInt($('#LogId').val()),
        MemberName: $('#MemberName').val(),
        WasteType: $('#WasteType').val(),
        Weight: parseFloat($('#Weight').val()),
        CenterName: $('#CenterName').val()
    };

    var url = $('#urlDisposalData').val().replace("DisposalList", "Update");
    $.ajax({
        url: url,
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded;charset=utf-8;',
        success: function () {
            alert('Record updated successfully!');
            HideModalPopUp();
            ShowDisposalData();
        },
        error: function () {
            alert("Güncelleme sırasında bir hata oluştu.");
        }
    });
}

// 5. SİLME (POST)
function Delete(id) {
    if (confirm("Are you sure you want to delete this record?")) {
        var url = $('#urlDisposalData').val().replace("DisposalList", "Delete") + "?id=" + id;
        $.ajax({
            url: url,
            type: 'POST',
            success: function () {
                alert('Record deleted successfully!');
                ShowDisposalData();
            },
            error: function () {
                alert("Silme işlemi başarısız oldu.");
            }
        });
    }
}
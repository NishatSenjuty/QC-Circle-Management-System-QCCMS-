
/*
///////////////////////////////////////
        ADMIN SIGN IN SECTION START
///////////////////////////////////////
*/
//console.log(platform);

$.getJSON('https://api.ipify.org?format=json', function (data) {
    console.log(data.ip);
});

var find_ip = "";

//$("#user_sign_up_form").on("submit", function (e) {
//    e.preventDefault();
//    if ($('#user_sign_up_form')[0].checkValidity() === false) {
//        event.stopPropagation();
//    } else {
//        grecaptcha.execute();
//    }
//});


//function user_sign_up(token) {

//    if ($('#user_sign_up_form')[0].checkValidity() === false) {
//        event.stopPropagation();
//    }
//    else {

$("#user_sign_up_form").on("submit", function (e) {
    e.preventDefault();
    if ($('#user_sign_up_form')[0].checkValidity() === false) {
        e.stopPropagation();
    } else {
        grecaptcha.execute();
    }
});

// Called by reCAPTCHA (data-callback on the page) with the token
function user_sign_up(token) {

        var json = {
            verificationCode: $("#verificationCode").val(),
            response: token
        };
        console.log(json);
        $.ajax({
            url: "/ForgotPasswords/ForgotPasswordVerify/",
            type: "POST",
            data: json,
            dataType: "json",
            traditional: true,
            success: function (resp) {
                if (resp.error) {
                    iziToast.error({
                        title: 'Error!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    grecaptcha.reset();
                }
                else {
                    location.href = resp.url;
                }
            },
            error: function (a, b, err) {
                grecaptcha.reset();
                iziToast.error({
                    title: 'Error!',
                    message: 'Something went wrong. Please try again.',
                    position: 'bottomRight'
                });
            },
            beforeSend: function () {
                $("#sign_up_btn").empty();
                $("#sign_up_btn").append('<img src="/Content/assets/vendors/svg-loaders/circles.svg" class="text text-white" style="width: 2rem;height:2rem" alt="audio">');

            },
            complete: function () {
                $("#sign_up_btn").empty();
                $("#sign_up_btn").append('Verify');

            }
        });

    }


$.getJSON('https://api.ipify.org?format=jsonp&callback=?', function (data) {
    find_ip = data.ip;
})
/*
///////////////////////////////////////
        ADMIN SIGN IN SECTION END
///////////////////////////////////////
*/
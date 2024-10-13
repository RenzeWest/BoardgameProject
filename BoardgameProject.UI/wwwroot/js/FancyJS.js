function ShowPassword(inputFieldId) {
    const inputField = document.getElementById(inputFieldId);

    //if (inputField.type === "password") inputField.type = "text";
    //else inputField.type = "password";

}
function CheckDateIsOverEightteen(inputId, alcoholFieldId) {

    //console.log("Ran")
    //const inputDate = document.getElementById(inputId).value;
    //const alcoholField = document.getElementById(alcoholFieldId);
    //const currentDate = new Date();
    //let isOldEnough = true;

    //if (currentDate.getFullYear() - parseInt(inputDate.split("-")[0]) < 18) isOldEnough = false;
    //else if ((currentDate.getFullYear() - parseInt(inputDate.split("-")[0]) === 18) && (currentDate.getMonth() + 1 - parseInt(inputDate.split("-")[1]) < 0)) isOldEnough = false;
    //else if ((currentDate.getFullYear() - parseInt(inputDate.split("-")[0]) === 18) && (currentDate.getMonth() + 1 - parseInt(inputDate.split("-")[1]) === 0) && (currentDate.getDate() - parseInt(inputDate.split("-")[2]) < 0)) isOldEnough = false;
    //else if (inputDate.getFullYear() < 1800) isOldEnough = false; // invalid date

    //if (!isOldEnough) {
    //    alcoholField.disabled = true;
    //    alcoholField.checked = true;
    //} else {
    //    alcoholField.disabled = false;
    //    alcoholField.checked = false;
    //}

}

function LoginButtonClicked() {
    document.getElementById("LoginButton").innerHTML = `Aan het inloggen...`;
    document.getElementById("LoginButton").classList.remove("col-12");
    document.getElementById("LoginButton").classList.add("col-10");

    document.getElementById("ShowSpinner").innerHTML = `<div class="spinner-border"></div>`;
    document.getElementById("ShowSpinner").classList.add("d-block");
    document.getElementById("ShowSpinner").classList.remove("d-none");

}

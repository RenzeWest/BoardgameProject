function ShowPassword(inputFieldId) {
    const inputField = document.getElementById(inputFieldId);

    if (inputField.type === "password") inputField.type = "text";
    else inputField.type = "password";

}
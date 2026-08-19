```javascript
function ValidarLogin() {

    var usuario = document.getElementById("nombreUsuario").value.trim();
    var contrasenia = document.getElementById("contrasenia").value.trim();

    if (usuario == "") {
        alert("Tenés que ingresar un nombre de usuario");
        return false;
    }

    if (contrasenia == "") {
        alert("Tenés que ingresar una contraseña");
        return false;
    }

    return true;
}


function ValidarRegistro() {

    var nombre = document.getElementById("nombre").value.trim();
    var apellido = document.getElementById("apellido").value.trim();
    var usuario = document.getElementById("nombreUsuario").value.trim();
    var contrasenia = document.getElementById("contrasenia").value.trim();

    if (nombre == "") {
        alert("Tenés que ingresar tu nombre");
        return false;
    }

    if (apellido == "") {
        alert("Tenés que ingresar tu apellido");
        return false;
    }

    if (usuario == "") {
        alert("Tenés que ingresar un nombre de usuario");
        return false;
    }

    if (usuario.length < 4) {
        alert("El nombre de usuario debe tener al menos 4 caracteres");
        return false;
    }

    if (contrasenia == "") {
        alert("Tenés que ingresar una contraseña");
        return false;
    }

    if (contrasenia.length < 4) {
        alert("La contraseña debe tener al menos 4 caracteres");
        return false;
    }

    if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$/.test(nombre)) {
        alert("El nombre solo puede tener letras");
        return false;
    }

    if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$/.test(apellido)) {
        alert("El apellido solo puede tener letras");
        return false;
    }

    return true;
}
```

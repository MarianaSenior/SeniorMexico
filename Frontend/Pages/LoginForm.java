package com.seniormexico.frontend.pages;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;



public class LoginForm {

    @NotNull(message = "El número de empleado es obligatorio.")
    @Positive(message = "Ingresa un número de empleado válido.")
    private Long employeeNumber;

    @NotBlank(message = "La contraseña es obligatoria.")
    private String password;

    public Long getEmployeeNumber() {
        return employeeNumber;
    }

    public void setEmployeeNumber(Long employeeNumber) {
        this.employeeNumber = employeeNumber;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }
}
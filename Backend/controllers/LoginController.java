

@Controller
public class LoginController {

    @GetMapping("/Login")
    public String mostrarLogin(Model model) {
        model.addAttribute("loginForm", new LoginForm());
        return "login";
    }

    @PostMapping("/Login")
    public String procesarLogin(
            @Valid @ModelAttribute("loginForm") LoginForm loginForm,
            BindingResult bindingResult,
            Model model) {

        if (bindingResult.hasErrors()) {
            return "login";
        }

        // Conecta aquí tu servicio para autenticar las credenciales.
        model.addAttribute(
                "mensaje",
                "Formulario validado. Falta conectar el servicio de autenticación."
        );

        return "login";
    }
}
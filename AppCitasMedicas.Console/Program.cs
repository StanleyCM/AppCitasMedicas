using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Console.Menus;
using AppCitasMedicas.Console.Notifications;
using AppCitasMedicas.Console.Repositories;

// DIP: Program.cs realiza el wiring manual entre abstracciones e implementaciones concretas.
// YAGNI/KISS: se evita un contenedor de inyeccion de dependencias porque el ejercicio no lo requiere.
var especialidadRepo = new EspecialidadRepository();
var pacienteRepo = new PacienteRepository();
var medicoRepo = new MedicoRepository();
var citaRepo = new CitaRepository();
var notificador = new ConsoleNotificador();

var especialidadService = new EspecialidadService(especialidadRepo);
var pacienteService = new PacienteService(pacienteRepo);
var medicoService = new MedicoService(medicoRepo, especialidadRepo);
var notificacionService = new NotificacionService(notificador);
var citaService = new CitaService(citaRepo, pacienteRepo, medicoRepo, notificacionService);

new MenuSeleccionUsuario(pacienteService, medicoService, especialidadService, citaService).Iniciar();

using PdfSharp;
using Polyclinic.Data;
using Polyclinic.Forms;
using Polyclinic.Reports;
using Polyclinic.Reports;
using Polyclinic.Repositories;
using Polyclinic.Repositories.Implementations;
using Serilog;
using Serilog.Events;
using Unity;
using Unity.Lifetime;

namespace Polyclinic
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            PdfSharpLicense.SetAgplLicense();

            Log.Logger = new LoggerConfiguration().WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day).CreateLogger();
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.RegisterType<DataContext>(new TransientLifetimeManager());
            container.RegisterType<IPatientRepository, PatientRepository>();
            container.RegisterType<IDoctorRepository, DoctorRepository>();
            container.RegisterType<IDiseaseRepository, DiseaseRepository>();
            container.RegisterType<IVisitRepository, VisitRepository>();
            container.RegisterType<ISickLeaveRepository, SickLeaveRepository>();
            container.RegisterType<IPatientDoctorRepository, PatientDoctorRepository>();
            container.RegisterType<ReportWord>();
            container.RegisterType<ReportExcel>();
            container.RegisterType<ReportPdf>();
            return container;
        }
    }
}
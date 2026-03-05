using Autofac;
using USON.Application.Interfaces;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;
using USON.Infrastructure.Repositories;
using USON.Infrastructure.Services;

namespace USON.Web
{
    public class WebModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
            builder.RegisterType<AlumniProfileRepository>().As<IAlumniProfileRepository>().InstancePerLifetimeScope();
            builder.RegisterType<NoticeRepository>().As<INoticeRepository>().InstancePerLifetimeScope();
            builder.RegisterType<DonationRepository>().As<IDonationRepository>().InstancePerLifetimeScope();
            builder.RegisterType<CommitteeMemberRepository>().As<ICommitteeMemberRepository>().InstancePerLifetimeScope();
            builder.RegisterType<ProgramPhotoRepository>().As<IProgramPhotoRepository>().InstancePerLifetimeScope();

            builder.RegisterType<AlumniService>().As<IAlumniService>().InstancePerLifetimeScope();
            builder.RegisterType<NoticeService>().As<INoticeService>().InstancePerLifetimeScope();
            builder.RegisterType<DonationService>().As<IDonationService>().InstancePerLifetimeScope();
            builder.RegisterType<CommitteeService>().As<ICommitteeService>().InstancePerLifetimeScope();
            builder.RegisterType<PhotoService>().As<IPhotoService>().InstancePerLifetimeScope();
            builder.RegisterType<ProgramPhotoService>().As<IProgramPhotoService>().InstancePerLifetimeScope();
        }
    }
}

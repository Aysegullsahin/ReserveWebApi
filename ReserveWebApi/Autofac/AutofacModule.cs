using Autofac;
using Reservation.BLL.Service.Abstract;
using Reservation.BLL.Service.Concrete;
using Reservation.DAL.UoW.Abstract;
using Reservation.DAL.UoW.Concrete;

namespace Reservation.Api.Autofac
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<EventService>().As<IEventService>().InstancePerLifetimeScope();
            builder.RegisterType<ReserveService>().As<IReserveService>().InstancePerLifetimeScope();
            builder.RegisterType<UserService>().As<IUserService>().InstancePerLifetimeScope();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();

        }
    }
}


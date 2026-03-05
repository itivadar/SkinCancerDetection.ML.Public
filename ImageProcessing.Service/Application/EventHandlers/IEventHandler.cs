using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ImageProcessing.Service.Application.Events
{
	public interface IEventHandler<TEvent>  where TEvent: IEvent
	{
		void Handle(TEvent @event);
	}
}

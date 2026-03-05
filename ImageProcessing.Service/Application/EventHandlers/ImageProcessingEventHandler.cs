using DotNetCore.CAP;
using ImageProcessing.Service.Application.Interfaces;
using ImageProcessing.Service.Domain.Requests;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.Service.Application.Events
{
	public class ImageProcessingEventHandler : IEventHandler<ImageUploadedEvent>, ICapSubscribe
	{
		private readonly IMediator _mediator;

		public ImageProcessingEventHandler(IMediator mediator)
		{
			_mediator = mediator;
		}

		[CapSubscribe("image.uploaded")]
		public void Handle(ImageUploadedEvent @event)
		{
			var Request = new ProcessImageRequest(@event.UserId,
				@event.ImageId,
				@event.ImageUrl);

			_mediator.Send(Request);
		}

	}
}

using Nop.Core.Data;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Messages;
using Nop.Data;
using Nop.Services.Customers;
using Nop.Services.Events;
using Nop.Services.Messages;
using NUnit.Framework;
using Moq;
using NUnit.Framework.Legacy;


namespace Nop.Services.Tests.Messages 
{
    [TestFixture]
    public class NewsLetterSubscriptionServiceTests : ServiceTest
    {
        private Mock<IEventPublisher> _eventPublisherMock;
        private Mock<IRepository<NewsLetterSubscription>> _newsLetterSubscriptionRepositoryMock;
        private Mock<IRepository<Customer>> _customerRepositoryMock;
        private Mock<ICustomerService> _customerServiceMock;
        private Mock<IDbContext> _dbContextMock;

        [SetUp]
        public new void SetUp()
        {
            _eventPublisherMock = new Mock<IEventPublisher>();
            _newsLetterSubscriptionRepositoryMock = new Mock<IRepository<NewsLetterSubscription>>();
            _customerRepositoryMock = new Mock<IRepository<Customer>>();
            _customerServiceMock = new Mock<ICustomerService>();
            _dbContextMock = new Mock<IDbContext>();
        }

        /// <summary>
        /// Verifies the active insert triggers subscribe event.
        /// </summary>
        [Test]
        public void VerifyActiveInsertTriggersSubscribeEvent()
        {
            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            var subscription = new NewsLetterSubscription { Active = true, Email = "test@test.com" };
            service.InsertNewsLetterSubscription(subscription, true);

            _eventPublisherMock.Verify(x => x.Publish(It.Is<EmailSubscribedEvent>(e => e.Subscription == subscription)), Times.AtLeastOnce);
        }

        /// <summary>
        /// Verifies the delete triggers unsubscribe event.
        /// </summary>
        [Test]
        public void VerifyDeleteTriggersUnsubscribeEvent()
        {
            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            var subscription = new NewsLetterSubscription { Active = true, Email = "test@test.com" };
            service.DeleteNewsLetterSubscription(subscription, true);

            _eventPublisherMock.Verify(x => x.Publish(It.Is<EmailUnsubscribedEvent>(e => e.Subscription == subscription)), Times.AtLeastOnce);
        }

        /// <summary>
        /// Verifies the email update triggers unsubscribe and subscribe event.
        /// </summary>
        [Test]
        [Ignore("Ignoring until a solution to the IDbContext methods are found. -SRS")]
        public void VerifyEmailUpdateTriggersUnsubscribeAndSubscribeEvent()
        {
            //Prepare the original result
            var originalSubscription = new NewsLetterSubscription { Active = true, Email = "test@test.com" };
            _newsLetterSubscriptionRepositoryMock.Setup(m => m.GetById(It.IsAny<object>())).Returns(originalSubscription);

            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            var subscription = new NewsLetterSubscription { Active = true, Email = "test@somenewdomain.com" };
            service.UpdateNewsLetterSubscription(subscription, true);

            _eventPublisherMock.Verify(x => x.Publish(It.Is<EmailUnsubscribedEvent>(e => e.Subscription == originalSubscription)), Times.AtLeastOnce);
            _eventPublisherMock.Verify(x => x.Publish(It.Is<EmailSubscribedEvent>(e => e.Subscription == subscription)), Times.AtLeastOnce);
        }

        /// <summary>
        /// Verifies the inactive to active update triggers subscribe event.
        /// </summary>
        [Test]
        [Ignore("Ignoring until a solution to the IDbContext methods are found. -SRS")]
        public void VerifyInactiveToActiveUpdateTriggersSubscribeEvent()
        {
            //Prepare the original result
            var originalSubscription = new NewsLetterSubscription { Active = false, Email = "test@test.com" };
            _newsLetterSubscriptionRepositoryMock.Setup(m => m.GetById(It.IsAny<object>())).Returns(originalSubscription);

            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            var subscription = new NewsLetterSubscription { Active = true, Email = "test@test.com" };

            service.UpdateNewsLetterSubscription(subscription, true);

            _eventPublisherMock.Verify(x => x.Publish(It.Is<EmailSubscribedEvent>(e => e.Subscription == subscription)), Times.AtLeastOnce);
        }

        /// <summary>
        /// Verifies the insert event is fired.
        /// </summary>
        [Test]
        public void VerifyInsertEventIsFired()
        {
            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            service.InsertNewsLetterSubscription(new NewsLetterSubscription { Email = "test@test.com" });

            _eventPublisherMock.Verify(x => x.EntityInserted(It.IsAny<NewsLetterSubscription>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Verifies the update event is fired.
        /// </summary>
        [Test]
        [Ignore("Ignoring until a solution to the IDbContext methods are found. -SRS")]
        public void VerifyUpdateEventIsFired()
        {
            //Prepare the original result
            var originalSubscription = new NewsLetterSubscription { Active = false, Email = "test@test.com" };

            _newsLetterSubscriptionRepositoryMock.Setup(m => m.GetById(It.IsAny<object>())).Returns(originalSubscription);
            var service = new NewsLetterSubscriptionService(_dbContextMock.Object, _newsLetterSubscriptionRepositoryMock.Object,
                _customerRepositoryMock.Object, _eventPublisherMock.Object, _customerServiceMock.Object);

            service.UpdateNewsLetterSubscription(new NewsLetterSubscription { Email = "test@test.com" });

            _eventPublisherMock.Verify(x => x.EntityUpdated(It.IsAny<NewsLetterSubscription>()), Times.AtLeastOnce);
        }
    }
}

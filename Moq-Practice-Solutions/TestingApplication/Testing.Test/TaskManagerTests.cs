using Moq;
using Testing.Domain.Interfaces.API;
using Testing.Domain.Interfaces.UI;
using Testing.Domain.Models;

public class TaskManagerTests
{
    // ============================================================
    // Задание 1. Тесты для ITasksApiClient
    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task GetTasksAsync_ShouldReturnListOfTasks()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Создаем ожидаемый список задач, который должен вернуть API
        var expectedTasks = new List<Testing.Domain.Models.Task>
        {
            new Testing.Domain.Models.Task {
                Id = 1,
                Title = "Task 1",
                Status = "New"
            },
            new Testing.Domain.Models.Task {
                Id = 2,
                Title = "Task 2",
                Status = "In Progress"
            }
        };

        // Настраиваем Stub: при вызове GetTasksAsync() возвращать expectedTasks
        mockClient.Setup(x => x.GetTasksAsync()).ReturnsAsync(expectedTasks);

        // ACT: вызываем тестируемый метод
        var result = await mockClient.Object.GetTasksAsync();

        // ASSERT: проверяем, что результат соответствует ожидаемому
        Assert.Equal(expectedTasks, result);

        // Проверяем, что метод был вызван ровно 1 раз
        mockClient.Verify(x => x.GetTasksAsync(), Times.Once);
    }

    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task GetTaskAsync_WithExistingId_ShouldReturnTask()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Создаем ожидаемую задачу, которая вернется при запросе ID=1
        var expectedTask = new Testing.Domain.Models.Task
        {
            Id = 1,
            Title = "Task 1",
            Status = "New"
        };

        // Настраиваем Stub: при вызове GetTaskAsync(1) возвращать expectedTask
        mockClient.Setup(x => x.GetTaskAsync(1)).ReturnsAsync(expectedTask);

        // ACT: вызываем метод с существующим ID
        var result = await mockClient.Object.GetTaskAsync(1);

        // ASSERT: проверяем, что вернулась ожидаемая задача
        Assert.Equal(expectedTask, result);

        // Проверяем, что метод был вызван ровно 1 раз с ID=1
        mockClient.Verify(x => x.GetTaskAsync(1), Times.Once);
    }

    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task GetTaskAsync_WithNonExistingId_ShouldReturnNull()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Настраиваем Stub: при вызове GetTaskAsync(999) возвращать null
        mockClient.Setup(x => x.GetTaskAsync(999)).ReturnsAsync((Testing.Domain.Models.Task)null!);

        // ACT: вызываем метод с несуществующим ID
        var result = await mockClient.Object.GetTaskAsync(999);

        // ASSERT: проверяем, что вернулся null
        Assert.Null(result);

        // Проверяем, что метод был вызван ровно 1 раз с ID=999
        mockClient.Verify(x => x.GetTaskAsync(999), Times.Once);
    }

    // ============================================================
    // Задание 2. Тесты для ITasksApiClient (продолжение)
    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task CreateTaskAsync_WithValidData_ShouldReturnTaskWithId()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Создаем запрос на создание задачи
        var request = new TaskRequest
        {
            Title = "New Task",
            AssignedTo = 1
        };

        // Создаем ожидаемую задачу, которая вернется после создания
        var expectedTask = new Testing.Domain.Models.Task
        {
            Id = 123,
            Title = "New Task",
            Status = "New"
        };

        // Настраиваем Stub: при вызове CreateTaskAsync с любым TaskRequest возвращать expectedTask
        mockClient.Setup(x => x.CreateTaskAsync(It.IsAny<TaskRequest>()))
                  .ReturnsAsync(expectedTask);

        // ACT: вызываем метод создания задачи
        var result = await mockClient.Object.CreateTaskAsync(request);

        // ASSERT: проверяем, что вернулась ожидаемая задача
        Assert.Equal(expectedTask, result);

        // Проверяем, что у задачи присвоен ID
        Assert.Equal(123, result.Id);

        // Проверяем, что метод был вызван ровно 1 раз с любым TaskRequest
        mockClient.Verify(x => x.CreateTaskAsync(It.IsAny<TaskRequest>()), Times.Once);
    }

    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task CreateTaskAsync_WithEmptyTitle_ShouldThrowException()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Настраиваем Stub: при вызове CreateTaskAsync с любым TaskRequest выбрасывать исключение
        mockClient.Setup(x => x.CreateTaskAsync(It.IsAny<TaskRequest>()))
                  .ThrowsAsync(new ArgumentException("Заголовок не может быть пустым"));

        // ACT & ASSERT: проверяем, что метод выбрасывает исключение при пустом заголовке
        await Assert.ThrowsAsync<ArgumentException>(
            () => mockClient.Object.CreateTaskAsync(new TaskRequest { Title = "" })
        );
    }

    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task DeleteTaskAsync_WithValidId_ShouldCallDelete()
    {
        // ARRANGE: создаем mock-объект для API клиента задач
        var mockClient = new Mock<ITasksApiClient>();

        // Настраиваем Stub: при вызове DeleteTaskAsync(1) ничего не возвращать (Task.CompletedTask)
        mockClient.Setup(x => x.DeleteTaskAsync(1)).Returns(System.Threading.Tasks.Task.CompletedTask);

        // ACT: вызываем метод удаления задачи
        await mockClient.Object.DeleteTaskAsync(1);

        // ASSERT: проверяем, что метод был вызван ровно 1 раз с ID=1
        mockClient.Verify(x => x.DeleteTaskAsync(1), Times.Once);
    }

    // ============================================================
    // Задание 3. E2E-тест сценария "Создание и назначение задачи"
    // ============================================================

    [Fact]
    public async System.Threading.Tasks.Task CreateAndAssignTask_ShouldCompleteSuccessfully()
    {
        // ============================================================
        // ARRANGE: настройка Stub для API-клиентов
        // ============================================================

        // Создаем mock для API клиента задач
        var mockTaskClient = new Mock<ITasksApiClient>();

        // Создаем задачу, которая будет возвращаться при создании
        var createdTask = new Testing.Domain.Models.Task
        {
            Id = 999,
            Title = "Test Task",
            Status = "New",
            AssignedTo = 1
        };

        // Stub: при создании задачи возвращать createdTask
        mockTaskClient.Setup(x => x.CreateTaskAsync(It.IsAny<TaskRequest>()))
                      .ReturnsAsync(createdTask);

        // Stub: при удалении задачи ничего не возвращать
        mockTaskClient.Setup(x => x.DeleteTaskAsync(999))
                      .Returns(System.Threading.Tasks.Task.CompletedTask);

        // Создаем mock для API клиента пользователей
        var mockUserClient = new Mock<IUsersApiClient>();

        // Stub: при получении списка пользователей возвращать список с одним пользователем
        mockUserClient.Setup(x => x.GetUsersAsync())
                      .ReturnsAsync(new List<User> {
                          new User {
                              Id = 1,
                              Name = "Admin"
                          }
                      });

        // ============================================================
        // ARRANGE: настройка Mock для UI-страниц (POM)
        // ============================================================

        // Создаем mocks для всех страниц
        var mockDashboardPage = new Mock<IDashboardPage>();
        var mockTaskListPage = new Mock<ITaskListPage>();
        var mockTaskDetailsPage = new Mock<ITaskDetailsPage>();
        var mockLoginPage = new Mock<ILoginPage>();

        // Настройка цепочки переходов между страницами
        // LoginAs() → DashboardPage
        mockLoginPage.Setup(x => x.LoginAs("admin@test.com", "password"))
                     .Returns(mockDashboardPage.Object);

        // GoToTasks() → TaskListPage
        mockDashboardPage.Setup(x => x.GoToTasks())
                         .Returns(mockTaskListPage.Object);

        // SelectTask(999) → TaskDetailsPage
        mockTaskListPage.Setup(x => x.SelectTask(999))
                        .Returns(mockTaskDetailsPage.Object);

        // Настройка поведения страницы деталей задачи
        mockTaskDetailsPage.Setup(x => x.GetTitle())
                           .Returns("Test Task");
        mockTaskDetailsPage.Setup(x => x.GetStatus())
                           .Returns("New");

        // ============================================================
        // ACT: выполнение действий (UI + API)
        // ============================================================

        // 1. Действия через UI (Mock)
        var dashboardPage = mockLoginPage.Object.LoginAs("admin@test.com", "password");
        var taskListPage = dashboardPage.GoToTasks();
        var taskDetailsPage = taskListPage.SelectTask(999);

        // 2. Действия через API (Stub)
        var task = await mockTaskClient.Object.CreateTaskAsync(
            new TaskRequest { Title = "Test Task", AssignedTo = 1 }
        );

        // 3. Очистка через API
        await mockTaskClient.Object.DeleteTaskAsync(task.Id);

        // ============================================================
        // ASSERT: проверка результатов
        // ============================================================

        // Проверка UI: страница деталей задачи отображает правильные данные
        Assert.Equal("Test Task", taskDetailsPage.GetTitle());
        Assert.Equal("New", taskDetailsPage.GetStatus());

        // Проверка вызовов UI: каждый метод был вызван ровно 1 раз
        mockLoginPage.Verify(x => x.LoginAs("admin@test.com", "password"), Times.Once);
        mockDashboardPage.Verify(x => x.GoToTasks(), Times.Once);
        mockTaskListPage.Verify(x => x.SelectTask(999), Times.Once);

        // Проверка вызовов API: создание и удаление вызваны по 1 разу
        mockTaskClient.Verify(x => x.CreateTaskAsync(It.IsAny<TaskRequest>()), Times.Once);
        mockTaskClient.Verify(x => x.DeleteTaskAsync(999), Times.Once);
    }
}
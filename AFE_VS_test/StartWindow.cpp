#include "StartWindow.hpp"

StartWindow::StartWindow(QWidget* parent) : QMainWindow(parent)
{
	// Центральный виджет вместо отдельного 
	QWidget* centralWidget = new QWidget(this);
	setCentralWidget(centralWidget);

	this->setWindowTitle(());

	QVBoxLayout* layout = new QVBoxLayout(centralWidget);

	btnSkt265 = new QPushButton("Метер СКТ-265Д", centralWidget);
	btn45D20 = new QPushButton("Метер 45Д-20-2", centralWidget);
	btnSkt232 = new QPushButton("Метер СКТ-232Б", centralWidget);

	layout->addWidget(btn45D20);
	layout->addWidget(btnSkt265);
	layout->addWidget(btnSkt232);

	//btnSkt232->setMinimumWidth(200);
	//btnSkt232->setMinimumHeight(50);
	//btnSkt232->setStyleSheet("QPushButton{"
	//	"background-color: #323232;"
	//	"color: #CCCCCC;"
	//	"border-style: outset;"
	//	"border-width: 2px;"
	//	"border-radius: 10px;"
	//	"border-color: #CCCCCC;"
	//	"font: bold 14px;"
	//	"min-width: 10em;"
	//	"padding: 6px;"
	//	"}"
	//	"QPushButton::pressed{"
	//	"background-color:  #666666;"
	//	"border-style: inset;"
	//	"}");


	QObject::connect(btnSkt232, &QPushButton::clicked, this, [this]() { openStepWindow("СКТ-232Б"); });
	QObject::connect(btn45D20, &QPushButton::clicked, this, [this]() { openStepWindow("45Д-20-2"); });
	QObject::connect(btnSkt265, &QPushButton::clicked, this, [this]() { openStepWindow("СКТ-265Д"); });
}

void StartWindow::openStepWindow(const QString &deviceName)
{
	QCoreApplication::setApplicationName("Метер");

	StepWindow* stepWindow = new StepWindow(deviceName);
	stepWindow->setAttribute(Qt::WA_DeleteOnClose); // Удалить из памяти при закрытии
	stepWindow->showMaximized();					// Открываем во весь экран

	this->close();									// Закрываем текущее окно
}

//int StartWindow::BtnSkt232()
//{
//	StepWindow *s; // 45Д20-2; СКТ-232Б; СКТ-265Д
//	QCoreApplication::setApplicationName("Метер");
//	s = new StepWindow("СКТ-232Б");
//	window->close();
//	return 0;
//}
//
//int StartWindow::Btn45D20()
//{
//	StepWindow *s; // 45Д20-2; СКТ-232Б; СКТ-265Д
//	QCoreApplication::setApplicationName("Метер");
//	s = new StepWindow("45Д20-2");
//	window->close();
//	return 0;
//}
//
//int StartWindow::BtnSkt265()
//{
//	StepWindow *s; // 45Д20-2; СКТ-232Б; СКТ-265Д
//	QCoreApplication::setApplicationName("Метер");
//	s = new StepWindow("СКТ-265Д");
//	window->close();
//	return 0;
//}
//
//void StartWindow::CreateWindow()
//{
//	
//}

StartWindow::~StartWindow()
{

}

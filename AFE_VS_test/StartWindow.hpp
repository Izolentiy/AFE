#pragma once
#include "Monitoring.h"

class StartWindow : public QMainWindow
{
	Q_OBJECT // Обязательно для стилей QSS и слотов

public:
	// Ключевое слово explicit для предовтращения неявных преобразований
	explicit StartWindow(QWidget* parent = nullptr);
	~StartWindow();

private slots:
	void openStepWindow(const QString& deviceName); // Один слот вместо 3 методов

private:
	//int BtnSkt232();
	//int Btn45D20();
	//int BtnSkt265();
	//void CreateWindow();

	// При использовании сырых указателей лучше всегда занулять их, для избежания UB
	QPushButton* btnSkt232 = nullptr;
	QPushButton* btnSkt265 = nullptr;
	QPushButton* btn45D20 = nullptr;

	//QWidget* window = new QWidget();// Главное окно
};


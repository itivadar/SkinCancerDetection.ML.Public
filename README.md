# Skin cancer detection system using Machine Learning

The scope of this solution is to help users to detect skin cancer in early stages. One of the features allows users to upload photos of their skin moles in the application. The photos are later checked for skin cancer detection using **Machine Learning** algorithms. The result would be a probability that the mole will develop into skin cancer.

The architecture of the system is based on **Microservices with Event-Driven Design** in mind. 
 
Tech stack:

- **Back-end**
  - C#/.NET
  - ML.NET
  - MediatR
  - CAP
  - SQL
  - ImageSharp
- **Front-end**
  - React
  - Material UI
- **Messaging**
  - RabbitMQ
  - SignalR

Please note that this repo does not contain the source code of the whole system. 


## Overview
![Flow](Pic/complete-flow.gif)

## System Design 
The system consists of multiple microservices:

* __Web application__
      Provides the UI interface, authorization and authentication for user requests. 

* __Image processing service__
    * Enhances the image quality by applying the Gray World Algorithm to the uploaded photos.

* __The machine learning service__
    * The trained model  classifies the user's pictures.

* __RabbitMQ (external service)__
     * Provides communication abilities between all the other components.
     * Communication between microservices is done using events 
* __imagekit.io (external service)__

    * External service which provides storage for uploaded photos. Offer access to the data for all the microservices. 

Each microservice manages a single functionality and it can be hosted independently of the others. Communication between components is done through a message broker. The client can access the system with the front-end application which is loaded in the browser. The front-end application is compatible with devices with small screen size.


## The machine learning model 

The machine learning model (including training and consuming the model) was implemented using [ML. NET](https://dotnet.microsoft.com/en-us/apps/machinelearning-ai/ml-dotnet) library. 


The number of photos used is 2940 divided into two classes: malignant and benign with about the same number of photos in each class.

| Class      | Photos |
| ---------- | ------ |
| malignant  | 1433   |
| benign     | 1507   |
| total      | 2940   |

The proportion between training and validation sets was 80:20.

## See the progress in real-time 
![Design](Pic/real-time.jpg)

The user can see the progress of the photos through the processing pipeline. There are four steps before the results are ready. The steps which are completed are marked by a blue check, the current one is marked by a spinning circle and the future steps are shown in gray. 

- **Validate**
  - Checks the uploaded file against predefined rules (size, type, etc.).
  - Implemented by the Web App service.

- **Store**
  - Uploads the file to imagekit.io storage.
  - Implemented by the Web App service.

- **Enhance**
  - Applies a filter that boosts brightness.
  - Implemented by the Image Processing service.

- **Analyze**
  - Classifies each photo as malignant or benign.
  - Implemented by the Machine Learning service.

The communication follows the Pub / Sub pattern to provide decoupling for each microservice. The RabbitMQ is the broker message which acts as the infrastructure for communications. 

## Details page
![Details](Pic/details.png)

The details page shows the thumbnai and a pie chart so user can check the model confidence. 


## History page
![History page](Pic/history.png)

One of the most important part  of early detection is watching how a mole changes over time. An increase in size might be a sign that further investigations are needed. To help users track the evolution of their skin moles, I created the history page where all the uploaded photos can be viewed. 
Search functionality is provided for the history page.

## Dark theme 
Of course, the application features a cool looking dark theme.

![Dark theme](Pic/dark-theme.png)

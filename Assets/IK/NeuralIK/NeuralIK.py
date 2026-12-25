#! /usr/local/bin/python3
# Must have `numpy`, `tensorflow`, `keras`, and `pyzmq` pip installed
from keras import optimizers
from keras import layers
from keras import losses
from keras.models import Sequential
from keras.layers import Dense
import tensorflow as tf
import numpy as np
import random
import zmq

numEpochs = 10000; epochsPerIteration = 50; curEpoch = 0
context = zmq.Context()
socket = context.socket(zmq.PAIR)
socket.bind("tcp://*:12345")
socket.SNDTIMEO = 1000
socket.RCVTIMEO = 1000
socket.LINGER = 0

# fix random seed for reproducibility
np.random.seed(7)

# create and compile model
XY = [[], []]
leakyrelu = layers.LeakyReLU(alpha=0.3)
model = Sequential()
model.add(Dense(16, input_dim=2, activation=leakyrelu))
model.add(Dense(16, activation=leakyrelu))
model.add(Dense(16, activation=leakyrelu))
model.add(Dense(2, activation="linear"))

# find the tip of the arm for each row of [base angle, elbow angle]
# (the first index is which sample in the batch it is, and the second index is which angle)
def forwardKinematics(angles):
    base = angles[:, 0]; elbow = angles[:, 1]
    return tf.stack([tf.sin(base) + tf.sin(base + elbow), tf.cos(base) + tf.cos(base + elbow)], axis=1)

# compare where the tips end up instead of the angles, since different angles can reach the same place
def FKLoss(y_true, y_pred):
    return losses.mean_squared_error(forwardKinematics(y_true), forwardKinematics(y_pred))

model.compile(loss=FKLoss, optimizer="adam", metrics=['accuracy'])

# the main training/simulation loop
while (curEpoch < numEpochs):
    # generate a series of uniform random positions to simulate
    output = ""
    for i in range(2048):
         output += str(random.uniform(-2.0, 2.0)) + "," + str(random.uniform(-1.0, 2.0)) + ";"
    socket.send_string("s " + output[:-1], 0)

    #split/parse received data into matrices and fit the network to it (skip if only received prediction query)
    data = str(socket.recv())[2:-1]
    dataStrings = data.split(";")
    if(len(dataStrings) > 1):
        XY[0] = []; XY[1] = []
        for i in range(len(dataStrings)-1):
            sampleStrings = dataStrings[i].split(",")
            XY[0].append([float(sampleStrings[0]), float(sampleStrings[1])])
            XY[1].append([float(sampleStrings[2]), float(sampleStrings[3])])

        #fit the model for a few epochs
        model.fit(np.asarray(XY[0]), np.asarray(XY[1]), epochs=epochsPerIteration, batch_size=128, verbose=1)# initial_epoch = curEpoch)
        curEpoch += epochsPerIteration

    #visualize the prediction from the last sample
    visualizationStrings = dataStrings[-1].split(",")
    prediction = model.predict(np.asarray([[float(visualizationStrings[0]), float(visualizationStrings[1])]]))
    socket.send_string("v " + str(prediction[0][0]) + "," + str(prediction[0][1]))

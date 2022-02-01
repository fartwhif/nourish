const self = this;
self.scale = 20;

const PortType = {
    MAIN: 0,
    HOLD: 1,
    PRE: 2
};

function tris_start() {
    self.colsHold = 4;
    self.rowsHold = 4;
    self.colsPre = 4;
    self.rowsPre = 4;
    self.colsMain = 9;
    self.rowsMain = 20;
    
    self.xHold = 1;
    self.yHold = 1;
    self.xPre = 1;
    self.yPre = self.yHold + 2 + self.rowsHold + 2;
    self.xMain = self.colsHold + 5;
    self.yMain = 1;
    
    
    const {ipcRenderer: {send}} = require("electron");
    $("div#stage-container").css("height", self.scale * (self.rowsMain + 4));
    self.stage = acgraph.create('stage-container');

    const bgMain = self.stage.rect(xMain, yMain, self.colsMain + 2, self.rowsMain + 2);
    bgMain.stroke({color: "#656565"}, 1, '1', 'bevel', 'butt');
    bgMain.fill("#000000 1");
    bgMain.scale(self.scale, self.scale);

    const bgHold = self.stage.rect(xHold, yHold, self.colsHold + 2, self.rowsHold + 2);
    bgHold.stroke({color: "#656565"}, 1, '1', 'bevel', 'butt');
    bgHold.fill("#000000 1");
    bgHold.scale(self.scale, self.scale);
    
    const bgPre = self.stage.rect(xPre, yPre, self.colsPre + 2, self.rowsPre + 2);
    bgPre.stroke({color: "#656565"}, 1, '0 1 0', 'bevel', 'butt');
    bgPre.fill("#000000 1");
    bgPre.scale(self.scale, self.scale);


    Mousetrap.bind(['a', 'left'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_DPAD_LEFT');
    });
    Mousetrap.bind(['c', 'space'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_X');//blast
    });
    Mousetrap.bind(['s', 'down'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_DPAD_DOWN');
    });
    Mousetrap.bind(['d', 'right'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_DPAD_RIGHT');
    });
    Mousetrap.bind(['w', 'up'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_A');//spin
    });
    Mousetrap.bind(['f'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_B');//hold
    });
    Mousetrap.bind(['g'], function () {
        send("tris-btn", 'SDL_CONTROLLER_BUTTON_START');//pause
    });

    // ipcRenderer.on('asynchronous-reply', (event, arg) => {
    //     const message = `Asynchronous message reply: ${arg}`;
    //     document.getElementById('async-reply').innerHTML = message;
    // });



}



function DrawBlock(x, y, c, t) {
    // console.log("DrawBlock: x: " + x + "  y: " + y + "  c: " + c);

    let xOffset = 0;
    let yOffset = 0;
    console.log(t);
    switch (t) {
        case PortType.MAIN:
            xOffset = self.xMain;
            yOffset = self.yMain;
            break;
        case PortType.HOLD:
            xOffset = self.xHold;
            yOffset = self.yHold;
            break;
        case PortType.PRE:
            xOffset = self.xPre;
            yOffset = self.yPre;
            break;
    }
    xOffset += 1;
    yOffset += 1;
    var block = self.stage.rect(x + xOffset, y + yOffset, 1, 1);


    block.stroke({color: c}, 0, '1', 'miter', 'miter');
    block.fill("" + c + " 1");
    block.scale(self.scale, self.scale);


    // block.setPosition(x*10,y*10);

    // var pattern = stage.hatchFill('backward-diagonal', '#2196F3 0.9', 1);
    // block.fill(pattern);
    // block.stroke('2 #000000 0.9');
}